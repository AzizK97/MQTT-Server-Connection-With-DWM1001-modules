# Hygiene Monitoring API

Backend server for a **hospital hand‑hygiene monitoring system** based on
Decawave **DWM1001** ultra‑wideband (UWB) positioning modules.

The goal: make sure clinical staff disinfect their hands **before** they approach
a patient, and give them immediate visual feedback (a green or red LED on the
device they wear).

---

## 1. How the system works

### Hardware

Every physical node is a **module** = a `DWM1001` UWB board + a `Raspberry Pi Zero
2 W`. The Pi reads the position the DWM1001 computes and publishes it to an MQTT
broker over Wi‑Fi.

There are two kinds of modules:

| Type | Where it is | Role |
|------|-------------|------|
| **Anchor** (`Ancre`) | Fixed next to patient beds, sinks, and disinfection / sanitising stations | Reference point for UWB trilateration **and** a hygiene checkpoint |
| **Mobile tag** (`Infirmier`) | Worn by each staff member | Reports its position; receives a hygiene flag back and lights the matching LED |

### Data flow

```
 DWM1001 + Pi Zero 2 W  ──MQTT──▶  Mosquitto broker  ──MQTT──▶  .NET server (this repo)
   (mobile tag)              hygiene/location/#                       │
        ▲                                                             │  locate tag,
        │                                                             │  evaluate hygiene state,
        └───────────────  hygiene flag (green / red)  ◀───────────────┘  persist to PostgreSQL
```

### Hygiene logic (runs in this .NET server)

1. Each mobile tag continuously publishes its `(X, Y, Z)` position.
2. The server matches the message to a staff member by `TagDeviceId` (auto‑creating
   the record on first contact).
3. It checks the tag position against the anchors / zones:
   - Passing through a **disinfection** anchor/zone ⇒ tag becomes **`Desinfecte`**.
   - Entering a **patient** zone while still `NonDesinfecte` ⇒ hygiene violation,
     tag stays **`NonDesinfecte`**.
4. The resulting state is stored on the `Infirmier` record and appended to the
   `EvenementSanitaire` history log.
5. The state is sent back to the module as a flag, which drives the LED:
   - 🟢 **green** = `Desinfecte` (sanitised)
   - 🔴 **red** = `NonDesinfecte` (not sanitised)

> **Current status:** the server ingests, locates and persists every message, and
> stores the hygiene state / event history. The proximity evaluation and the
> return flag path (and real‑time push via SignalR) are the next milestones — see
> the `TODO` in `Services/MqttClientService.cs`.

---

## 2. Tech stack

- **.NET / ASP.NET Core** Web API (`net9.0`, runs on the .NET 10 runtime via `RollForward`)
- **Entity Framework Core** + **Npgsql** → PostgreSQL
- **MQTTnet** (managed client) for broker connectivity
- **Swashbuckle / Swagger** for API docs
- Frontend is a **separate Flutter app** (not in this repo); CORS is pre‑configured for it

---

## 3. Prerequisites

| Requirement | Notes |
|-------------|-------|
| .NET SDK 9 or 10 | Arch: `sudo pacman -S dotnet-sdk aspnet-runtime` |
| PostgreSQL | Must have a database matching the connection string below |
| MQTT broker | e.g. Mosquitto on `localhost:1883` (optional for API‑only use) |

### First‑time PostgreSQL setup (Arch example)

```bash
sudo -u postgres initdb --locale=C.UTF-8 --encoding=UTF8 -D /var/lib/postgres/data   # once
sudo systemctl enable --now postgresql
sudo -u postgres psql -c "ALTER USER postgres PASSWORD 'azizkanoun**';"
sudo -u postgres psql -c "CREATE DATABASE hygiene_monitoring_db;"
```

### MQTT broker (Mosquitto)

```bash
sudo pacman -S mosquitto
sudo systemctl enable --now mosquitto      # or: mosquitto -p 1883 -v
```

---

## 4. Configuration

Connection string lives in **`appsettings.Development.json`** (used when
`ASPNETCORE_ENVIRONMENT=Development`, which is the default for `dotnet run`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=hygiene_monitoring_db;Username=postgres;Password=azizkanoun**"
}
```

Other settings:

| What | Where | Default |
|------|-------|---------|
| MQTT broker host/port | `Services/MqttClientService.cs` (`WithTcpServer`) | `localhost:1883` |
| Subscribed topic | `Services/MqttClientService.cs` | `hygiene/location/#` |
| Listen URLs | `Properties/launchSettings.json` | `http://localhost:5050`, `https://localhost:7003` |
| CORS allowed origin (Flutter app) | `Program.cs` | `http://localhost:42953` |

---

## 5. Build & run

```bash
dotnet restore
dotnet run                     # http profile → http://localhost:5050
# or
dotnet run --launch-profile https
```

The database schema is created/updated automatically on startup
(`dbContext.Database.Migrate()` in `Program.cs`).

- Swagger UI: <http://localhost:5050/swagger>
- Uploaded floor‑plan images are served from `/images/<file>` (`wwwroot/images/`)

### EF Core migrations

```bash
dotnet tool install --global dotnet-ef      # once
dotnet ef migrations add <Name>
dotnet ef database update
```

---

## 6. MQTT message format

**Topic:** `hygiene/location/<anything>` (server subscribes to `hygiene/location/#`)

**Payload (JSON):**

```json
{
  "TagDeviceId": "TAG-001",
  "Timestamp": "2026-08-29T10:15:00Z",
  "X": 12.34,
  "Y": 5.67,
  "Z": 1.10,
  "EtatSanitaire": "Desinfecte",
  "DerniereAction": "Desinfectionenregistree",
  "Description": "passage station de désinfection"
}
```

| Field | Type | Values |
|-------|------|--------|
| `EtatSanitaire` | enum | `Inconnu`, `NonDesinfecte`, `Desinfecte` |
| `DerniereAction` | enum | `Desinfectionenregistree`, `EntreeZonePatientNonDesinfecte`, `EntreeZonePatientDesinfecte`, `PositionMiseAjour` |

Test publish with Mosquitto:

```bash
mosquitto_pub -h localhost -t hygiene/location/TAG-001 -m '{"TagDeviceId":"TAG-001","Timestamp":"2026-08-29T10:15:00Z","X":1,"Y":2,"Z":1,"EtatSanitaire":"Desinfecte","DerniereAction":"Desinfectionenregistree","Description":"test"}'
```

---

## 7. REST API

Base URL: `http://localhost:5050`

| Resource | Endpoints |
|----------|-----------|
| **Anchors** (`/api/Ancres`) | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| **Staff / nurses** (`/api/Infirmier`) | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| **Zones** (`/api/Zones`) | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| **Floor plan** (`/api/FloorPlan`) | `POST /Upload` (multipart), `GET /Current` |

---

## 8. Data model

| Entity | Purpose | Key fields |
|--------|---------|------------|
| `Ancre` | Fixed anchor module | `DeviceId` (unique), `Name`, `X/Y/Z`, `IsInitiator` |
| `Infirmier` | Staff member + their mobile tag | `TagDeviceId` (unique), `Name`, `LastKnownX/Y/Z`, `LastUpdated`, `CurrentEtatSanitaire`, `LastDesinfectionDate` |
| `Zone` | Rectangular area on the floor plan | `Name`, `Type` (`Desinfection` / `Patient` / `Autre`), `X1,Y1,X2,Y2` |
| `EvenementSanitaire` | Immutable hygiene event log | `InfirmierId`, `TypeEvenement`, `Timestamp`, `X/Y/Z`, `Description` |

---

## 9. Project structure

```
Controllers/     REST endpoints (Ancres, Infirmier, Zones, FloorPlan)
Services/        Business logic + MqttClientService (background MQTT consumer)
Models/          EF Core entities and enums
DTOs/            MQTT payload + request DTOs
Data/            ApplicationDbContext
Migrations/      EF Core migrations
wwwroot/images/  Uploaded floor-plan images (served statically)
Program.cs       Startup, DI, pipeline, auto-migrate
```

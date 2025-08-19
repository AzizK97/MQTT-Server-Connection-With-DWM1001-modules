using HygieneMonitoringApi.Data;
using HygieneMonitoringApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HygieneMonitoringApi.Services
{
    public class ZoneService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ZoneService> _logger;

        public ZoneService(ApplicationDbContext context, ILogger<ZoneService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Zone>> GetAllZones()
        {
            _logger.LogInformation("Récupération de toutes les zones.");
            return await _context.Zones.ToListAsync();
        }

        public async Task<Zone?> GetZoneById(int id)
        {
            _logger.LogInformation($"Récupération de la zone avec l'ID {id}.");
            return await _context.Zones.FindAsync(id);
        }

        public async Task<Zone> CreateZone(Zone zone)
        {
            _logger.LogInformation($"Création d'une nouvelle zone: {zone.Name}");
            _context.Zones.Add(zone);
            await _context.SaveChangesAsync();
            return zone;
        }

        public async Task<bool> UpdateZone(int id, Zone zone)
        {
            if (id != zone.Id)
            {
                _logger.LogWarning($"Tentative de mise à jour de la zone échouée : ID de la route ({id}) ne correspond pas à l'ID de la requête ({zone.Id}).");
                return false;
            }

            _context.Entry(zone).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Zone avec l'ID : {id} mise à jour avec succès.");
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ZoneExists(id))
                {
                    _logger.LogWarning($"Tentative de mise à jour de la zone échouée : La zone avec l'ID {id} n'existe pas.");
                    return false;
                }
                else
                {
                    throw;
                }
            }
        }

        public async Task<bool> DeleteZone(int id)
        {
            var zone = await _context.Zones.FindAsync(id);
            if (zone == null)
            {
                _logger.LogWarning($"Tentative de suppression de la zone échouée : La zone avec l'ID {id} n'existe pas.");
                return false;
            }

            _context.Zones.Remove(zone);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Zone avec l'ID : {id} supprimée avec succès.");
            return true;
        }

        private async Task<bool> ZoneExists(int id)
        {
            return await _context.Zones.AnyAsync(z => z.Id == id);
        }
    }
}
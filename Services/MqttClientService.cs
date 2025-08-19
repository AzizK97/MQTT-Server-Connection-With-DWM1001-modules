using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using System.Text;
using System.Text.Json;
using HygieneMonitoringApi.DTOs;
using HygieneMonitoringApi.Data;
using HygieneMonitoringApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace HygieneMonitoringApi.Services
{
    public class MqttClientService : BackgroundService
    {
        private readonly ILogger<MqttClientService> _logger;
        private readonly IManagedMqttClient _mqttClient;
        private readonly IServiceProvider _serviceProvider;

        public MqttClientService(ILogger<MqttClientService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;

            var mqttFactory = new MqttFactory();
            _mqttClient = mqttFactory.CreateManagedMqttClient();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Service MQTT client démarré.");

            var options = new MqttClientOptionsBuilder()
                .WithClientId("HygieneMonitoringApi")
                .WithTcpServer("localhost", 1883) // test.mosquitto.prg for port 1883 and other ports information
                .WithCleanSession()
                .Build();

            var managedMqttClientOptions = new ManagedMqttClientOptionsBuilder()
                .WithClientOptions(options)
                .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
                .Build();

            _mqttClient.ApplicationMessageReceivedAsync += async e =>
            {
                _logger.LogInformation($"Message MQTT reçu sur le topic: {e.ApplicationMessage.Topic}");

                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.ToArray());

                if (e.ApplicationMessage.Topic.StartsWith("hygiene/location/"))
                {
                    await ProcessLocationMessage(payload);
                }
            };

            _mqttClient.ConnectedAsync += e =>
            {
                _logger.LogInformation("Connecté au broker MQTT.");
                return Task.CompletedTask;
            };

            _mqttClient.DisconnectedAsync += e =>
            {
                _logger.LogWarning($"Déconnecté du broker MQTT. Raison: {e.ClientWasConnected}");
                return Task.CompletedTask;
            };

            await _mqttClient.StartAsync(managedMqttClientOptions);

            await _mqttClient.SubscribeAsync(new[]{ new MqttTopicFilterBuilder().WithTopic("hygiene/location/#").Build()});
            _logger.LogInformation("Abonné au topic: 'hygiene/location/#'");

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task ProcessLocationMessage(string payload)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<MqttClientService>>();

                try
                {
                    var message = JsonSerializer.Deserialize<MqttLocationMessage>(payload);

                    if (message == null)
                    {
                        logger.LogError($"Impossible de désérialiser le message: {payload}");
                        return;
                    }

                    var infirmier = await dbContext.Infirmiers
                            .FirstOrDefaultAsync(i => i.TagDeviceId == message.TagDeviceId);

                    if (infirmier == null)
                    {
                        logger.LogWarning($"Infirmier avec TagDeviceId '{message.TagDeviceId}' non trouvé. Création d'un nouvel enregistrement");
                        infirmier = new Infirmier
                        {
                            TagDeviceId = message.TagDeviceId,
                            Name = $"Infirmier - {message.TagDeviceId}",
                            CurrentEtatSanitaire = message.EtatSanitaire,
                            LastKnownX = message.X,
                            LastKnownY = message.Y,
                            LastKnownZ = message.Z,
                            LastUpdated = message.Timestamp,
                            LastDesinfectionDate = (message.DernierAction == TypeEvenementSanitaire.Desinfectionenregistree)
                                                        ? message.Timestamp
                                                        : DateTime.MinValue
                        };
                        dbContext.Infirmiers.Add(infirmier);
                        await dbContext.SaveChangesAsync();
                        logger.LogInformation($"Nouveau infirmier créé avec l'ID: {infirmier.Id}");
                    }
                    else
                    {
                        infirmier.LastKnownX = message.X;
                        infirmier.LastKnownY = message.Y;
                        infirmier.LastKnownZ = message.Z;
                        infirmier.LastUpdated = message.Timestamp;
                        infirmier.CurrentEtatSanitaire = message.EtatSanitaire;

                        if (message.DernierAction == TypeEvenementSanitaire.Desinfectionenregistree)
                        {
                            infirmier.LastDesinfectionDate = message.Timestamp;
                        }
                        dbContext.Infirmiers.Update(infirmier);
                    }

                    var evenement = new EvenementSanitaire
                    {
                        InfirmierId = infirmier.Id,
                        TypeEvenement = message.DernierAction,
                        Timestamp = message.Timestamp,
                        X = message.X,
                        Y = message.Y,
                        Z = message.Z,
                        Description = message.Description
                    };
                    dbContext.EvenementsSanitaires.Add(evenement);

                    await dbContext.SaveChangesAsync();

                    logger.LogInformation($"Données de localisation et état sanitaire pour TagDeviceId {message.TagDeviceId} traitées et sauvegardées.");

                    // TODO: Ici, on déclencherez les mises à jour en temps réel via SignalR (prochaine étape)
                    // Exemple: _hubContext.Clients.All.SendAsync("ReceiveNurseUpdate", infirmier);
                }
                catch (JsonException ex)
                {
                    logger.LogError($"Erreur de désérialisation JSON du message MQTT: {ex.Message}. Payload: {payload}");

                }
                catch (Exception ex)
                {
                    logger.LogError($"Erreur lors du traitement du message MQTT: {ex.Message}. Payload: {payload}", ex);
                }
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Service MQTT client arrêté.");
            await _mqttClient.StopAsync();
            await base.StopAsync(stoppingToken);
        }
    }
}

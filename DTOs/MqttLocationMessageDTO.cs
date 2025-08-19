using System.Text.Json.Serialization;
using HygieneMonitoringApi.Models;

namespace HygieneMonitoringApi.DTOs
{
    public class MqttLocationMessage
    {
        [JsonPropertyName("TagDeviceId")]
        public string TagDeviceId { get; set; } = string.Empty;

        [JsonPropertyName("Timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("X")]
        public double X { get; set; }

        [JsonPropertyName("Y")]
        public double Y { get; set; }

        [JsonPropertyName("Z")]
        public double Z { get; set; }

        [JsonPropertyName("EtatSanitaire")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public EtatSanitaire EtatSanitaire { get; set; }

        [JsonPropertyName("DerniereAction")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TypeEvenementSanitaire DernierAction { get; set; }

        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
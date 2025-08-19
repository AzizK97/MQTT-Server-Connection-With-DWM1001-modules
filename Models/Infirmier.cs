using System.ComponentModel.DataAnnotations;

namespace HygieneMonitoringApi.Models
{
    public enum EtatSanitaire
    {
        Inconnu,
        NonDesinfecte,
        Desinfecte,
    }

    public class Infirmier
    {
        public int Id { get; set; } 
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string TagDeviceId { get; set; } = string.Empty;
        public double LastKnownX { get; set; }
        public double LastKnownY { get; set; }
        public double LastKnownZ { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public EtatSanitaire CurrentEtatSanitaire { get; set; } = EtatSanitaire.Inconnu;
        public DateTime LastDesinfectionDate { get; set; } = DateTime.MinValue;
    }
}
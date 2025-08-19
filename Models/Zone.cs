using System.ComponentModel.DataAnnotations;

namespace HygieneMonitoringApi.Models
{
    public enum TypeZone
    {
        Desinfection,
        Patient,
        Autre
    }

    public class Zone
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public TypeZone Type { get; set; }

        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
    }
}
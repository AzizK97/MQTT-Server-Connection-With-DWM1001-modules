namespace HygieneMonitoringApi.Models
{
    public enum TypeEvenementSanitaire
    {
        Desinfectionenregistree,
        EntreeZonePatientNonDesinfecte,
        EntreeZonePatientDesinfecte,
        PositionMiseAjour
    }

    public class EvenementSanitaire
    {
        public int Id { get; set; }
        public int InfirmierId { get; set; }
        public TypeEvenementSanitaire TypeEvenement { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public string Description { get; set; } = string.Empty;

        public Infirmier? Infirmier { get; set; }
    }
}
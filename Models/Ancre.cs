namespace HygieneMonitoringApi.Models
{
    public class Ancre
    {
        public int Id { get; set; } 
        public string DeviceId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public bool IsInitiator { get; set; }
    }
}
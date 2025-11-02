namespace CarDashboard.Models
{
    public class MaintenanceSettings
    {
        public int OilChangeIntervalKm { get; set; } = 10000;
        public int OilChangeIntervalMonths { get; set; } = 12;
    }
}
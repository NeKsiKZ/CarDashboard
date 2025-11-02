using CarDashboard.Models;
using System;
using System.Linq;

namespace CarDashboard.Services
{
    public class MaintenanceAdvisor
    {
        public string GetOilChangeStatus(VehicleData data)
        {
            var lastOilChange = data.MaintenanceHistory
                .Where(r => r.Description.ToLower().Contains("olej"))
                .OrderByDescending(r => r.Date)
                .FirstOrDefault();

            if (lastOilChange == null)
            {
                return "Brak historii wymiany oleju. Zalecana kontrola.";
            }

            int kmSinceLastChange = data.CurrentMileage - lastOilChange.Mileage;
            int monthsSinceLastChange = (int)((DateTime.Now - lastOilChange.Date).TotalDays / 30.44);

            int kmToNextChange = data.Settings.OilChangeIntervalKm - kmSinceLastChange;
            int monthsToNextChange = data.Settings.OilChangeIntervalMonths - monthsSinceLastChange;

            if (kmToNextChange <= 0 || monthsToNextChange <= 0)
            {
                return $"! WYMAGANA WYMIANA OLEJU (Przekroczono o {-kmToNextChange} km lub {-monthsToNextChange} mies.)";
            }

            return $"Następna wymiana oleju za ok. {kmToNextChange} km lub {monthsToNextChange} mies.";
        }
    }
}
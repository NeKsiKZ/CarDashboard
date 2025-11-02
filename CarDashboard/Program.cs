using CarDashboard.Controllers;
using CarDashboard.Services;
using System;

namespace CarDashboard
{
    class Program
    {
        private const string DATA_FILE_NAME = "car_data.json";

        static void Main(string[] args)
        {
            Console.Title = "Car Dashboard v2.0 - Garaż";

            var storageService = new DataStorageService(DATA_FILE_NAME);
            var maintenanceAdvisor = new MaintenanceAdvisor();

            var appController = new CarController(storageService, maintenanceAdvisor);

            appController.Run();
        }
    }
}
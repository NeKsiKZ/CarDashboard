using CarDashboard.Models;
using CarDashboard.Services;
using CarDashboard.Views;
using System.Linq;
using System;
using System.IO;

namespace CarDashboard.Controllers
{
    public class CarController
    {
        private readonly DataStorageService _storage;
        private readonly MaintenanceAdvisor _advisor;
        private readonly ConsoleUI _view;

        private GarageData _garage;
        private VehicleData? _activeVehicle;

        public CarController(DataStorageService storage, MaintenanceAdvisor advisor)
        {
            _storage = storage;
            _advisor = advisor;
            _view = new ConsoleUI();
            _garage = _storage.LoadData();
        }

        public void Run()
        {
            bool isRunning = true;
            while (isRunning)
            {
                if (_garage.Vehicles.Count == 0)
                {
                    _view.ShowMessage("Twój garaż jest pusty. Dodajmy pierwszy pojazd.");
                    AddNewVehicle();
                    continue;
                }

                string choice = _view.SelectVehicleMenu(_garage.Vehicles);

                switch (choice)
                {
                    case "ADD_NEW":
                        AddNewVehicle();
                        break;

                    case "RESET_ALL":
                        ResetApplication();
                        break;

                    case "EXIT":
                        isRunning = false;
                        break;

                    default:
                        Guid selectedId = new Guid(choice);
                        _activeVehicle = _garage.Vehicles.FirstOrDefault(v => v.VehicleId == selectedId);

                        if (_activeVehicle != null)
                        {
                            RunVehicleLoop();
                            _activeVehicle = null;
                        }
                        break;
                }
            }

            _storage.SaveData(_garage);
            _view.ShowMessage("Dane garażu zapisane. Do widzenia!");
        }

        private void RunVehicleLoop()
        {
            if (_activeVehicle == null) return;

            bool isManagingVehicle = true;
            while (isManagingVehicle)
            {
                int choice = _view.ShowMainMenu(_activeVehicle);

                switch (choice)
                {
                    case 0: ShowDashboard(); break;
                    case 1: AddMaintenanceRecord(); break;
                    case 2: AddFuelRecord(); break;
                    case 3: ShowHistory(); break;
                    case 4: ShowFuelCalculator(); break;
                    case 5: UpdateMainMileage(); break;
                    case 6: UpdateSettings(); break;
                    case 7:
                        bool deleted = DeleteActiveVehicle();
                        if (deleted) isManagingVehicle = false;
                        break;
                    case 8:
                        isManagingVehicle = false;
                        break;
                }
            }
        }

        private void AddNewVehicle()
        {
            var setupData = _view.GetVehicleSetupData();

            var newVehicle = new VehicleData
            {
                VehicleId = Guid.NewGuid(),
                Make = setupData.Make,
                Model = setupData.Model,
                CurrentMileage = setupData.Mileage
            };

            _garage.Vehicles.Add(newVehicle);
            _storage.SaveData(_garage);
            _view.ShowMessage("Nowy pojazd został dodany do garażu.");
        }

        private void ResetApplication()
        {
            if (_view.ConfirmResetAll())
            {
                _storage.DeleteData();
                _garage = new GarageData();
                _view.ShowMessage("Wszystkie dane zostały usunięte.");
            }
            else
            {
                _view.ShowMessage("Operacja anulowana.");
            }
        }

        private bool DeleteActiveVehicle()
        {
            if (_activeVehicle == null) return false;

            string name = $"{_activeVehicle.Make} {_activeVehicle.Model}";
            if (_view.ConfirmDeletion(name))
            {
                _garage.Vehicles.Remove(_activeVehicle);
                _storage.SaveData(_garage);
                _view.ShowMessage($"Pojazd {name} został usunięty.");
                return true;
            }

            _view.ShowMessage("Operacja anulowana.");
            return false;
        }

        private void ShowDashboard()
        {
            if (_activeVehicle == null) return;
            string status = _advisor.GetOilChangeStatus(_activeVehicle);
            _view.ShowDashboard(_activeVehicle, status);
        }

        private void AddMaintenanceRecord()
        {
            if (_activeVehicle == null) return;
            var newRecord = _view.GetNewMaintenanceRecord(_activeVehicle.CurrentMileage);
            _activeVehicle.MaintenanceHistory.Add(newRecord);
            if (newRecord.Mileage > _activeVehicle.CurrentMileage)
            {
                _activeVehicle.CurrentMileage = newRecord.Mileage;
            }
            _view.ShowMessage("Nowy wpis serwisowy został dodany.");
        }

        private void AddFuelRecord()
        {
            if (_activeVehicle == null) return;
            var newRecord = _view.GetNewFuelRecord(_activeVehicle.CurrentMileage);
            _activeVehicle.FuelHistory.Add(newRecord);

            if (newRecord.Mileage > _activeVehicle.CurrentMileage)
            {
                _activeVehicle.CurrentMileage = newRecord.Mileage;
            }
            _view.ShowMessage("Nowy wpis tankowania został dodany.");
        }

        private void ShowHistory()
        {
            if (_activeVehicle == null) return;
            _view.ShowHistory(_activeVehicle);
        }

        private void ShowFuelCalculator()
        {
            if (_activeVehicle == null) return;
            var lastTwo = _activeVehicle.FuelHistory.OrderByDescending(f => f.Date).Take(2).ToList();

            if (lastTwo.Count < 2)
            {
                _view.ShowFuelCalculations(null, null);
                return;
            }

            var latest = lastTwo[0];
            var previous = lastTwo[1];
            int kmDriven = latest.Mileage - previous.Mileage;

            if (kmDriven <= 0)
            {
                _view.ShowError("Błąd obliczeń. Przebieg ostatniego tankowania jest mniejszy lub równy poprzedniemu.");
                return;
            }

            double litersUsed = latest.Liters;
            double lPer100Km = (litersUsed / kmDriven) * 100;
            double costPer100Km = lPer100Km * latest.PricePerLiter;
            _view.ShowFuelCalculations(lPer100Km, costPer100Km);
        }

        private void UpdateMainMileage()
        {
            if (_activeVehicle == null) return;
            int newMileage = _view.GetNewMileage(_activeVehicle.CurrentMileage);
            if (newMileage >= _activeVehicle.CurrentMileage)
            {
                _activeVehicle.CurrentMileage = newMileage;
                _view.ShowMessage($"Przebieg zaktualizowany na {newMileage} km.");
            }
            else
            {
                _view.ShowError("Nowy przebieg nie może być mniejszy niż obecny.");
            }
        }

        private void UpdateSettings()
        {
            if (_activeVehicle == null) return;
            var newSettings = _view.GetNewSettings(_activeVehicle.Settings);
            _activeVehicle.Settings = newSettings;
            _view.ShowMessage("Ustawienia zostały zaktualizowane.");
        }
    }
}
using CarDashboard.Models;
using System;
using System.Collections.Generic;

namespace CarDashboard.Views
{
    public class ConsoleUI
    {
        public string SelectVehicleMenu(List<VehicleData> vehicles)
        {
            int vehicleCount = vehicles.Count;
            int selectedIndex = 0;
            ConsoleKey key;

            string[] options = new string[vehicleCount + 3];
            for (int i = 0; i < vehicleCount; i++)
            {
                options[i] = $"{vehicles[i].Make} {vehicles[i].Model} ({vehicles[i].CurrentMileage} km)";
            }
            options[vehicleCount] = "--- Dodaj nowy pojazd ---";
            options[vehicleCount + 1] = "--- ZRESETUJ APLIKACJĘ (Usuń wszystko) ---";
            options[vehicleCount + 2] = "--- Wyjdź z aplikacji ---";


            do
            {
                Console.Clear();
                Console.WriteLine(@"
                  _..-------++._
              _.-'/ |      _||  \""--._
        __.--'`._/_\j_____/_||___\    `----.
   _.--'_____    |          \     _____    /
 _j    /,---.\   |        =o |   /,---.\   |_
[__]==// .-. \\==`===========/==// .-. \\=[__]
  `-._|\ `-' /|___\_________/___|\ `-' /|_.'
        `---'                     `---'  
               D A S H B O A R D
");
                Console.WriteLine("Wybierz pojazd (użyj strzałek góra/dół i Enter):");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"> {options[i]} <");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}  ");
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                }

            } while (key != ConsoleKey.Enter);

            if (selectedIndex < vehicleCount)
                return vehicles[selectedIndex].VehicleId.ToString();
            if (selectedIndex == vehicleCount)
                return "ADD_NEW";
            if (selectedIndex == vehicleCount + 1)
                return "RESET_ALL";

            return "EXIT";
        }
        public bool ConfirmResetAll()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- OSTRZEŻENIE: TRWAŁE USUNIĘCIE WSZYSTKICH DANYCH ---");
            Console.ResetColor();
            Console.WriteLine("\nCzy na pewno chcesz nieodwracalnie usunąć WSZYSTKIE");
            Console.WriteLine($"dane ze swojego Garażu? Tej operacji nie można cofnąć.");
            Console.WriteLine("\nAby potwierdzić, wpisz 'TAK' (wielkimi literami) i naciśnij Enter:");

            string confirmation = Console.ReadLine() ?? "";
            return confirmation.Trim() == "TAK";
        }

        public int ShowMainMenu(VehicleData activeVehicle)
        {
            string[] options = {
                "Panel główny (Dashboard)",
                "Dodaj wpis serwisowy",
                "Dodaj tankowanie",
                "Pokaż historię (serwis i tankowania)",
                "Kalkulator spalania",
                "Zaktualizuj główny przebieg",
                "Ustawienia",
                "--- USUŃ TEN POJAZD ---",
                "--- Wróć do Garażu (Zmień Pojazd) ---"
            };

            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"--- ZARZĄDZASZ: {activeVehicle.Make} {activeVehicle.Model} ---");
                Console.ResetColor();
                Console.WriteLine("Wybierz opcję (użyj strzałek góra/dół i Enter):");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"> {options[i]} <");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}  ");
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                }

            } while (key != ConsoleKey.Enter);

            return selectedIndex;
        }

        public (string Make, string Model, int Mileage) GetVehicleSetupData()
        {
            Console.Clear();
            Console.WriteLine("--- Dodawanie Nowego Pojazdu ---");

            string make = GetStringInput("Podaj markę: ");
            string model = GetStringInput("Podaj model: ");
            int mileage = GetIntInput("Podaj aktualny przebieg (km): ");
            return (make, model, mileage);
        }
        public bool ConfirmDeletion(string vehicleName)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- OSTRZEŻENIE: TRWAŁE USUNIĘCIE POJAZDU ---");
            Console.ResetColor();
            Console.WriteLine($"\nCzy na pewno chcesz nieodwracalnie usunąć WSZYSTKIE");
            Console.WriteLine($"dane dla pojazdu: {vehicleName}?");
            Console.WriteLine("\nTej operacji nie można cofnąć.");
            Console.WriteLine("\nAby potwierdzić, wpisz 'TAK' (wielkimi literami) i naciśnij Enter:");

            string confirmation = Console.ReadLine() ?? "";
            return confirmation.Trim() == "TAK";
        }

        public MaintenanceRecord GetNewMaintenanceRecord(int currentMileage)
        {
            Console.Clear();
            Console.WriteLine("--- Dodaj Nowy Wpis Serwisowy ---");
            var record = new MaintenanceRecord();
            record.Date = DateTime.Now;

            record.Mileage = GetIntInput($"Przebieg (obecny: {currentMileage}): ", currentMileage);
            record.Description = GetStringInput("Opis (np. Wymiana oleju i filtrów): ");
            record.Cost = GetDoubleInput("Koszt (PLN): ");

            return record;
        }

        public FuelRecord GetNewFuelRecord(int currentMileage)
        {
            Console.Clear();
            Console.WriteLine("--- Dodaj Nowe Tankowanie ---");
            var record = new FuelRecord();
            record.Date = DateTime.Now;

            record.Mileage = GetIntInput($"Przebieg (obecny: {currentMileage}): ", currentMileage);
            record.Liters = GetDoubleInput("Ilość zatankowanych litrów: ");
            record.PricePerLiter = GetDoubleInput("Cena za litr (PLN): ");

            return record;
        }

        public int GetNewMileage(int currentMileage)
        {
            Console.Clear();
            Console.WriteLine("--- Aktualizuj Główny Przebieg ---");
            return GetIntInput($"Podaj nowy przebieg (obecny: {currentMileage}): ", currentMileage);
        }

        public MaintenanceSettings GetNewSettings(MaintenanceSettings oldSettings)
        {
            Console.Clear();
            Console.WriteLine("--- Ustawienia Rekomendacji ---");
            var newSettings = new MaintenanceSettings();
            newSettings.OilChangeIntervalKm = GetIntInput($"Interwał wymiany oleju (km) (obecnie: {oldSettings.OilChangeIntervalKm}): ", oldSettings.OilChangeIntervalKm);
            newSettings.OilChangeIntervalMonths = GetIntInput($"Interwał wymiany oleju (mies.) (obecnie: {oldSettings.OilChangeIntervalMonths}): ", oldSettings.OilChangeIntervalMonths);
            return newSettings;
        }

        public void ShowDashboard(VehicleData data, string oilStatus)
        {
            Console.Clear();
            Console.WriteLine($"--- Panel Główny: {data.Make} {data.Model} ---");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Aktualny przebieg: {data.CurrentMileage} km");
            Console.ResetColor();
            Console.WriteLine("\n--- Status Serwisowy ---");

            if (oilStatus.StartsWith("!"))
                Console.ForegroundColor = ConsoleColor.Red;
            else
                Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(oilStatus);
            Console.ResetColor();
            Pause();
        }

        public void ShowHistory(VehicleData data)
        {
            Console.Clear();
            Console.WriteLine("--- Historia Serwisowa ---");
            if (data.MaintenanceHistory.Count == 0)
            {
                Console.WriteLine("Brak wpisów.");
            }
            foreach (var item in data.MaintenanceHistory.OrderByDescending(r => r.Date))
            {
                Console.WriteLine($"[{item.Date:yyyy-MM-dd}] @ {item.Mileage} km: {item.Description} (Koszt: {item.Cost:C})");
            }

            Console.WriteLine("\n--- Historia Tankowań ---");
            if (data.FuelHistory.Count == 0)
            {
                Console.WriteLine("Brak wpisów.");
            }
            foreach (var item in data.FuelHistory.OrderByDescending(r => r.Date))
            {
                Console.WriteLine($"[{item.Date:yyyy-MM-dd}] @ {item.Mileage} km: {item.Liters:F2} L * {item.PricePerLiter:C}/L = {item.Liters * item.PricePerLiter:C}");
            }
            Pause();
        }

        public void ShowFuelCalculations(double? lPer100Km, double? costPer100Km)
        {
            Console.Clear();
            Console.WriteLine("--- Kalkulator Spalania ---");
            if (lPer100Km.HasValue && costPer100Km.HasValue)
            {
                Console.WriteLine("Obliczenia na podstawie OSTATNICH DWÓCH tankowań (metoda 'od pełnego do pełnego'):");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Średnie spalanie: {lPer100Km.Value:F2} L / 100 km");
                Console.WriteLine($"Koszt przejechania 100 km: {costPer100Km.Value:C}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Za mało danych do obliczeń.");
                Console.WriteLine("Wymagane są co najmniej dwa wpisy o tankowaniu (do pełna).");
                Console.ResetColor();
            }
            Pause();
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine($"\n{message}");
            Pause();
        }

        public void ShowError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nBŁĄD: {error}");
            Console.ResetColor();
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
            Console.ReadKey(true);
        }

        private int GetIntInput(string prompt, int? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrEmpty(input) && defaultValue.HasValue)
                    return defaultValue.Value;

                if (int.TryParse(input, out int result) && result >= 0)
                    return result;

                Console.WriteLine("Nieprawidłowa wartość. Wpisz poprawną liczbę całkowitą (np. 123).");
            }
        }

        private double GetDoubleInput(string prompt, double? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrEmpty(input) && defaultValue.HasValue)
                    return defaultValue.Value;

                if (double.TryParse(input.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result) && result >= 0)
                    return result;

                Console.WriteLine("Nieprawidłowa wartość. Wpisz poprawną liczbę (np. 50.5 lub 7,2).");
            }
        }

        private string GetStringInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Wartość nie może być pusta.");
            }
        }
    }
}
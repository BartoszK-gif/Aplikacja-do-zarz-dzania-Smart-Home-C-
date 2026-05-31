using System;
using System.Collections.Generic;

namespace SmartHomeConsoleApp
{
    // URZĄDZENIA (LOGIKA BIZNESOWA)

    public class Device
    {
        public string Name { get; set; }
        public bool IsOn { get; set; }

        public Device(string name)
        {
            Name = name;
            IsOn = false;
        }

        public virtual void TurnOn() => IsOn = true;
        public virtual void TurnOff() => IsOn = false;

        public virtual string GetStatus()
        {
            string state = IsOn ? "WŁĄCZONE" : "WYŁĄCZONE";
            return $"{Name} | Status: {state}";
        }
    }

    public class Light : Device
    {
        public int Brightness { get; set; }

        public Light(string name) : base(name)
        {
            Brightness = 50; // Domyślnie 50%
        }

        public bool SetBrightness(int level)
        {
            if (level >= 0 && level <= 100)
            {
                Brightness = level;
                IsOn = level > 0;
                return true;
            }
            return false;
        }

        public override string GetStatus()
        {
            string state = IsOn ? "WŁĄCZONE" : "WYŁĄCZONE";
            return $"[Światło] {Name} | Status: {state} | Jasność: {Brightness}%";
        }
    }

    public class Thermostat : Device
    {
        public double TargetTemperature { get; set; }

        public Thermostat(string name, double temp = 22.0) : base(name)
        {
            TargetTemperature = temp;
            IsOn = true; // Termostaty zazwyczaj działają stale
        }

        public override string GetStatus()
        {
            string state = IsOn ? "AKTYWNY" : "NIEAKTYWNY";
            return $"[Termostat] {Name} | Status: {state} | Temp. docelowa: {TargetTemperature}°C";
        }
    }

    public class SmartPlug : Device
    {
        public double PowerConsumption { get; set; }

        public SmartPlug(string name) : base(name)
        {
            PowerConsumption = 0.0;
        }

        public void SimulateLoad(double watts)
        {
            PowerConsumption = IsOn ? watts : 0.0;
        }

        public override string GetStatus()
        {
            string state = IsOn ? "WŁĄCZONE" : "WYŁĄCZONE";
            double currentLoad = IsOn ? PowerConsumption : 0.0;
            return $"[Gniazdko] {Name} | Status: {state} | Pobór: {currentLoad}W";
        }
    }

    public class Room
    {
        public string Name { get; set; }
        public List<Device> Devices { get; set; }

        public Room(string name)
        {
            Name = name;
            Devices = new List<Device>();
        }

        public void AddDevice(Device device) => Devices.Add(device);

        public void TurnOffAll()
        {
            foreach (var device in Devices)
            {
                device.TurnOff();
            }
        }
    }

    public class AutomationRule
    {
        public string Name { get; set; }
        public int TriggerHour { get; set; }
        public string Action { get; set; }
        public Room TargetRoom { get; set; }

        public AutomationRule(string name, int hour, string action, Room room)
        {
            Name = name;
            TriggerHour = hour;
            Action = action;
            TargetRoom = room;
        }

        public bool Check(int currentHour)
        {
            if (currentHour == TriggerHour)
            {
                if (Action == "ALL_OFF")
                {
                    TargetRoom.TurnOffAll();
                }
                return true;
            }
            return false;
        }
    }

    // GŁÓWNA APLIKACJA KONSOLOWA

    class Program
    {
        private static Room dom = new Room("Główny Dom");
        private static List<AutomationRule> automations = new List<AutomationRule>();
        private static int currentHour = 12;

        static void Main(string[] args)
        {
            SetupDefaultData();

            while (true)
            {
                Console.Clear();
                ShowHeader();
                ShowDevices();
                ShowAutomations();
                ShowMenu();

                string wybor = Console.ReadLine().Trim();

                switch (wybor)
                {
                    case "1":
                        MenuToggleDevice();
                        break;
                    case "2":
                        MenuChangeParameters();
                        break;
                    case "3":
                        MenuAddDevice();
                        break;
                    case "4":
                        MenuChangeTime();
                        break;
                    case "0":
                        Console.WriteLine("\nZamykanie systemu Smart Home. Do widzenia!");
                        return;
                    default:
                        Console.WriteLine("\nNiepoprawny wybór! Naciśnij dowolny klawisz...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void SetupDefaultData()
        {
            dom.AddDevice(new Light("Lampa Salon"));
            dom.AddDevice(new Thermostat("Klimatyzacja", 22.0));
            dom.AddDevice(new SmartPlug("Gniazdko TV"));
            automations.Add(new AutomationRule("Cisza Nocna", 22, "ALL_OFF", dom));
        }

        private static void ShowHeader()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($" SYSTEM SMART HOME | Aktualna godzina: {currentHour:D2}:00");
            Console.WriteLine(new string('=', 50));
        }

        private static void ShowDevices()
        {
            Console.WriteLine("\n[URZĄDZENIA W DOMU]");
            if (dom.Devices.Count == 0)
            {
                Console.WriteLine(" Brak urządzeń.");
            }
            else
            {
                for (int i = 0; i < dom.Devices.Count; i++)
                {
                    Console.WriteLine($" {i + 1}. {dom.Devices[i].GetStatus()}");
                }
            }
        }

        private static void ShowAutomations()
        {
            Console.WriteLine("\n[AKTYWNE REGULY AUTOMATYZACJI]");
            foreach (var auto in automations)
            {
                Console.WriteLine($" - {auto.Name} o godz. {auto.TriggerHour}:00 -> Akcja: {auto.Action}");
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("\n" + new string('-', 50));
            Console.WriteLine("1. Włącz / Wyłącz urządzenie");
            Console.WriteLine("2. Zmień parametry (Jasność/Temp/Pobór prądu)");
            Console.WriteLine("3. Dodaj nowe urządzenie");
            Console.WriteLine("4. Zmień godzinę (Test automatyzacji)");
            Console.WriteLine("0. Wyjście");
            Console.WriteLine(new string('-', 50));
            Console.Write("Wybierz opcję: ");
        }

        private static void MenuToggleDevice()
        {
            if (dom.Devices.Count == 0) return;

            Console.Write("\nPodaj numer urządzenia: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= dom.Devices.Count)
            {
                var device = dom.Devices[idx - 1];
                if (device.IsOn) device.TurnOff(); else device.TurnOn();
            }
            else
            {
                Console.WriteLine("Niepoprawny numer!");
                Console.ReadKey();
            }
        }

        private static void MenuChangeParameters()
        {
            if (dom.Devices.Count == 0) return;

            Console.Write("\nPodaj numer urządzenia: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= dom.Devices.Count)
            {
                var device = dom.Devices[idx - 1];

                if (device is Light light)
                {
                    Console.Write("Podaj nową jasność (0-100): ");
                    if (int.TryParse(Console.ReadLine(), out int bright) && light.SetBrightness(bright))
                        Console.WriteLine("Zmieniono jasność.");
                    else
                        Console.WriteLine("Błędna wartość!");
                }
                else if (device is Thermostat thermo)
                {
                    Console.Write("Podaj nową temperaturę (°C): ");
                    if (double.TryParse(Console.ReadLine(), out double temp))
                        thermo.TargetTemperature = temp;
                }
                else if (device is SmartPlug plug)
                {
                    Console.Write("Podaj symulowane obciążenie (Waty): ");
                    if (double.TryParse(Console.ReadLine(), out double watts))
                        plug.SimulateLoad(watts);
                }
                Console.ReadKey();
            }
        }

        private static void MenuAddDevice()
        {
            Console.WriteLine("\n--- DODAWANIE URZĄDZENIA ---");
            Console.WriteLine("1. Światło | 2. Termostat | 3. Gniazdko");
            Console.Write("Wybierz typ: ");
            string typ = Console.ReadLine();

            Console.Write("Podaj nazwę urządzenia: ");
            string nazwa = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(nazwa)) return;

            if (typ == "1") dom.AddDevice(new Light(nazwa));
            else if (typ == "2") dom.AddDevice(new Thermostat(nazwa));
            else if (typ == "3") dom.AddDevice(new SmartPlug(nazwa));
        }

        private static void MenuChangeTime()
        {
            Console.Write("\nPodaj nową godzinę (0-23): ");
            if (int.TryParse(Console.ReadLine(), out int godzina) && godzina >= 0 && godzina <= 23)
            {
                currentHour = godzina;
                bool odpalono = false;

                foreach (var auto in automations)
                {
                    if (auto.Check(currentHour))
                    {
                        odpalono = true;
                    }
                }

                if (odpalono)
                {
                    Console.WriteLine("\n[ALERT] Wykryto regułę automatyzacji! Urządzenia zostały wyłączone.");
                    Console.ReadKey();
                }
            }
        }
    }
}
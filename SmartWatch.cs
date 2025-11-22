using System;

namespace Lab4.Net
{
    public class SmartWatch : Electronics, IMaintenanceService, IDeviceStatus
    {
        public int BatteryLife;

        public SmartWatch(string brand, double price, int year, int batteryLife)
            : base(brand, price, year)
        {
            if (batteryLife <= 0 && batteryLife > 24)
                throw new ArgumentException("Ввежіть коректну тривалість роботи батареї");
            BatteryLife = batteryLife;
        }

        public override double CalculateDepreciation()
        {
            int age = DateTime.Now.Year - Year;
            return Price * 0.1 * age;
        }

        public int GetMaintenanceInterval() => 6;

        public string GetMaintenanceInfo()
        {
            return $"SmartWatch {Brand} потребує обслуговування кожні {GetMaintenanceInterval()} місяців.";
        }

        public string GetStatus()
        {
            return $"заряд батареї {BatteryLife}%";
        }
    }
}

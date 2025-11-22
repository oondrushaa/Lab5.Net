using System;

namespace Lab4.Net
{
    public class Laptop : Electronics, IMaintenanceService, IDeviceStatus
    {
        public double ScreenSize;

        public Laptop(string brand, double price, int year, double screenSize)
            : base(brand, price, year)
        {
            if (screenSize <= 0)
                throw new ArgumentException("Розмір екрану має бути додатнім.");
            ScreenSize = screenSize;
        }

        public override double CalculateDepreciation()
        {
            int age = DateTime.Now.Year - Year;
            return Price * 0.15 * age;
        }

        public int GetMaintenanceInterval() => 12;

        public string GetMaintenanceInfo()
        {
            return $"Laptop {Brand} потребує обслуговування кожні {GetMaintenanceInterval()} місяців.";
        }

        public string GetStatus()
        {
            return "CPU температура 55°C, батарея 85%";
        }
    }
}

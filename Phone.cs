using System;

namespace Lab4.Net
{
    public class Phone : Electronics, IMaintenanceService, IDeviceFeatures
    {
        public int Memory;

        public Phone(string brand, double price, int year, int memory)
            : base(brand, price, year)
        {
            if (memory <= 0 && memory >= 1024)
                throw new ArgumentException("Введіть коректний ромір пам'яті");
            Memory = memory;
        }

        public override double CalculateDepreciation()
        {
            int age = DateTime.Now.Year - Year;
            return Price * 0.1 * age;
        }

        public int GetMaintenanceInterval() => 24;

        public string GetMaintenanceInfo()
        {
            return $"Phone {Brand} потребує обслуговування кожні {GetMaintenanceInterval()} місяців.";
        }

        public string GetSpecialFeature()
        {
            return $"Характеристики: Підтримка 5G, пам'ять {Memory}GB.";
        }
    }
}

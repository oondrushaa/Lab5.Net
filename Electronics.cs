using System;

namespace Lab4.Net
{
    public abstract class Electronics
    {
        public string Brand;
        public double Price;
        public int Year;

        public Electronics(string brand, double price, int year)
        {
            // Перевірки
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Введіть коректне ім'я бренду.");

            if (price < 0)
                throw new ArgumentException("Ціна не може бути від’ємною.");

            if (year <= 1990)
                throw new ArgumentException("Введіть коректний рік виробництва.");

            Brand = brand;
            Price = price;
            Year = year;
        }

        public virtual double CalculateDepreciation()
        {
            return 0;
        }

        public override string ToString()
        {
            return $"{Brand} ({Year})";
        }
    }
}

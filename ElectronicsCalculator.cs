using Lab4.Net;
using System.Collections.Generic;

namespace Lab4.Net
{
    public static class ElectronicsCalculator
    {
        public static double CalculateTotalDepreciation(List<Electronics> items)
        {
            double total = 0;
            for (int i = 0; i < items.Count; i++)
            {
                total += items[i].CalculateDepreciation();
            }

            return total;
        }
    }
}

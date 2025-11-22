using System;

namespace Lab4.Net
{
    public interface IMaintenanceService
    {
        int GetMaintenanceInterval();     // через скільки місяців потрібно обслуговування
        string GetMaintenanceInfo();      // інформація для DetailsTextBox
    }
}

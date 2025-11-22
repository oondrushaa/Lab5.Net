using System;

namespace Lab4.Net
{
    public interface IDeviceStatus
    {
        string GetStatus();               // стан пристрою (температура, батарея, сенсори)
    }
}

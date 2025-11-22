using NUnit.Framework;
using Lab4.Net;

namespace Lab4.Tests
{
    [TestFixture]
    public class SmartWatchTests
    {
        [Test]
        public void CalculateDepreciation_WorksCorrectly()
        {
            var watch = new SmartWatch("Garmin", 500, 2022, 30);

            double expected = 500 * 0.1 * (System.DateTime.Now.Year - 2022);

            Assert.That(watch.CalculateDepreciation(), Is.EqualTo(expected));
        }

        [Test]
        public void MaintenanceInfo_ReturnsCorrectString()
        {
            var watch = new SmartWatch("Garmin", 500, 2022, 30);

            string info = watch.GetMaintenanceInfo();

            Assert.That(info, Does.Contain("кожні 6 місяців"));
        }
    }
}

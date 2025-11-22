using NUnit.Framework;
using Lab4.Net;

namespace Lab4.Tests
{
    [TestFixture]
    public class LaptopTests
    {
        [Test]
        public void CalculateDepreciation_WorksCorrectly()
        {
            var laptop = new Laptop("HP", 2000, 2020, 16);

            double expected = 2000 * 0.15 * (System.DateTime.Now.Year - 2020);

            Assert.That(laptop.CalculateDepreciation(), Is.EqualTo(expected));
        }

        [Test]
        public void MaintenanceInfo_ReturnsCorrectString()
        {
            var laptop = new Laptop("HP", 2000, 2020, 16);

            string info = laptop.GetMaintenanceInfo();

            Assert.That(info, Does.Contain("кожні 12 місяців"));
        }
    }
}

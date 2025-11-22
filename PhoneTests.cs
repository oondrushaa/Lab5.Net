using NUnit.Framework;
using Lab4.Net;

namespace Lab4.Tests
{
    [TestFixture]
    public class PhoneTests
    {
        [Test]
        public void CalculateDepreciation_WorksCorrectly()
        {
            var phone = new Phone("Samsung", 1200, 2021, 256);

            double expected = 1200 * 0.1 * (System.DateTime.Now.Year - 2021);

            Assert.That(phone.CalculateDepreciation(), Is.EqualTo(expected));
        }

        [Test]
        public void MaintenanceInfo_ReturnsCorrectString()
        {
            var phone = new Phone("Samsung", 1200, 2021, 256);

            string info = phone.GetMaintenanceInfo();

            Assert.That(info, Does.Contain("кожні 24 місяців"));
        }
    }
}

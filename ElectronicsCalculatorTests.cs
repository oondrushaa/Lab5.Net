using NUnit.Framework;
using Lab4.Net;
using System.Collections.Generic;

namespace Lab4.Tests
{
    [TestFixture]
    public class ElectronicsCalculatorTests
    {
        [Test]
        public void CalculateTotalDepreciation_ReturnsCorrectSum()
        {
            var devices = new List<Electronics>
            {
                new Phone("Samsung", 1000, 2020, 128),
                new Laptop("Dell", 2000, 2018, 15.6)
            };

            double expected =
                devices[0].CalculateDepreciation() +
                devices[1].CalculateDepreciation();

            double actual = ElectronicsCalculator.CalculateTotalDepreciation(devices);

            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}

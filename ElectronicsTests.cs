using Lab4.Net;
using NUnit.Framework;
using System;

namespace Lab4.Tests
{
    [TestFixture]
    public class ElectronicsTests
    {
        [Test]
        public void InvalidBrand_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                new Laptop("", 1500, 2020, 15.6));

            Assert.That(ex.Message, Is.EqualTo("Введіть коректне ім'я бренду."));
        }

        [Test]
        public void NegativePrice_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                new Phone("Apple", -5, 2021, 128));

            Assert.That(ex.Message, Is.EqualTo("Ціна не може бути від’ємною."));
        }

        [Test]
        public void InvalidYear_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                new SmartWatch("Xiaomi", 200, 1980, 20));

            Assert.That(ex.Message, Is.EqualTo("Введіть коректний рік виробництва."));
        }
    }
}

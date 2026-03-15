using Domain.Modeli;
using NUnit.Framework;
using System;

namespace Tests.DomainTests.Models
{
    [TestFixture]
    public class RacunTests
    {
        [Test]
        public void Konstruktor_PopunjenOkej()
        {
            var r = new Racun("Pera", DateTime.Now, 1000, 1);

            Assert.That(r.ImeMehanicara, Is.EqualTo("Pera"));
            Assert.That(r.UkupanIznos, Is.EqualTo(1000));
            Assert.That(r.voziloId, Is.EqualTo(1));
        }
    }
}
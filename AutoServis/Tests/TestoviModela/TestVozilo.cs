using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.DomainTests.Models
{
    [TestFixture]
    public class VoziloTests
    {
        [Test]
        public void Konstruktor_PopunjenOkej()
        {
            var v = new Vozilo("NS123AB", "BMW", "X5", TipVozila.Putnicko, 50000, false);

            Assert.That(v.Registracija, Is.EqualTo("NS123AB"));
            Assert.That(v.Marka, Is.EqualTo("BMW"));
            Assert.That(v.Model, Is.EqualTo("X5"));
            Assert.That(v.Tip, Is.EqualTo(TipVozila.Putnicko));
            Assert.That(v.ProcenjenaCenaUsluge, Is.EqualTo(50000));
            Assert.That(v.Servisirano, Is.False);
        }
    }
}
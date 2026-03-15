using Domain.Enumeracije;
using Domain.Modeli;
using NUnit.Framework;

namespace Tests.DomainTests.Models
{
    [TestFixture]
    public class KorisnikTests
    {
        [Test]
        public void Konstruktor_PopunjenOkej()
        {
            var k = new Korisnik("pera123", "lozinka", "Pera Peric", UlogaKorisnika.Mehanicar);

            Assert.That(k.KorisnickoIme, Is.EqualTo("pera123"));
            Assert.That(k.Lozinka, Is.EqualTo("lozinka"));
            Assert.That(k.ImePrezime, Is.EqualTo("Pera Peric"));
            Assert.That(k.Uloga, Is.EqualTo(UlogaKorisnika.Mehanicar));
        }
    }
}
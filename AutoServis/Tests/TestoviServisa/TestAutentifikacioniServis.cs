using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.AutenftikacioniServisi;

namespace Tests.DomainTests.Services
{
    [TestFixture]
    public class AutentifikacioniServisTests
    {
        [Test]
        public void Prijava_Success()
        {
            var mockRepo = new Mock<IkorisnikRepozitorijum>();
            var mockLogger = new Mock<IDogadjajServis>();

            var korisnik = new Korisnik("pera123", "lozinka", "Pera Peric", UlogaKorisnika.Mehanicar);
            mockRepo.Setup(r => r.PronadjiKorisnikaPoKorImenu("pera123")).Returns(korisnik);

            var servis = new AutentifikacioniServis(mockRepo.Object, mockLogger.Object);
            var (uspesno, pronadjen) = servis.Prijava("pera123", "lozinka");

            Assert.That(uspesno, Is.True);
            Assert.That(pronadjen.KorisnickoIme, Is.EqualTo("pera123"));
        }

        [Test]
        public void Prijava_Failure()
        {
            var mockRepo = new Mock<IkorisnikRepozitorijum>();
            var mockLogger = new Mock<IDogadjajServis>();

            var korisnik = new Korisnik("pera123", "lozinka", "Pera Peric", UlogaKorisnika.Mehanicar);
            mockRepo.Setup(r => r.PronadjiKorisnikaPoKorImenu("pera123")).Returns(korisnik);

            var servis = new AutentifikacioniServis(mockRepo.Object, mockLogger.Object);
            var (uspesno, pronadjen) = servis.Prijava("pera123", "pogresno");

            Assert.That(uspesno, Is.False);
            Assert.That(pronadjen.KorisnickoIme, Is.EqualTo(string.Empty));
        }
    }
}
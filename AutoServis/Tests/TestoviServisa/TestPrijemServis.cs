using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.PrijemServisi;

namespace Tests.DomainTests.Services
{
    [TestFixture]
    public class PrijemServisTests
    {
        [Test]
        public void DodajNovoVozilo_Success()
        {
            var mockVozilaRepo = new Mock<IVoziloRepozitorijum>();
            var mockLogger = new Mock<IDogadjajServis>();

            mockVozilaRepo.Setup(r => r.PronadjiVoziloPoRegBroj("NS123AB")).Returns(new Vozilo());
            mockVozilaRepo.Setup(r => r.BrojVozilaKojaCekaju()).Returns(0);
            mockVozilaRepo.Setup(r => r.DodajVozilo(It.IsAny<Vozilo>())).Returns<Vozilo>(v => { v.Id = 1; return v; });

            var servis = new PrijemServis(mockVozilaRepo.Object, mockLogger.Object);
            var vozilo = servis.DodajVoziloNaServis("NS123AB", "BMW", "X5", TipVozila.Putnicko, 50000);

            Assert.That(vozilo.Id, Is.Not.EqualTo(0));
            Assert.That(vozilo.Registracija, Is.EqualTo("NS123AB"));
        }
    }
}
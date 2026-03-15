using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.NaplataServisi;
using System;

namespace Tests.DomainTests.Services
{
    [TestFixture]
    public class ServisPrePodneTests
    {
        [Test]
        public void ZavrsiServis_IzdajRacun_Popust()
        {
            var mockVozilaRepo = new Mock<IVoziloRepozitorijum>();
            var mockRacuniRepo = new Mock<IRacunZaNaplatuRepozitorijum>();
            var mockLogger = new Mock<IDogadjajServis>();

            var vozilo = new Vozilo("NS123AB", "BMW", "X5", TipVozila.Putnicko, 1000, false);
            mockVozilaRepo.Setup(r => r.PronadjiVoziloPoId(1)).Returns(vozilo);
            mockVozilaRepo.Setup(r => r.AzurirajVozilo(vozilo)).Returns(true);
            mockRacuniRepo.Setup(r => r.DodajRacun(It.IsAny<Racun>())).Returns<Racun>(r => r);

            var servis = new ServisPrePodne(mockVozilaRepo.Object, mockRacuniRepo.Object, mockLogger.Object);
            var racun = servis.ZavrsiServisIIzdajRacun(1, "Pera");

            Assert.That(racun.UkupanIznos, Is.EqualTo(850)); // 15% popust
            Assert.That(vozilo.Servisirano, Is.True);
        }
    }
}
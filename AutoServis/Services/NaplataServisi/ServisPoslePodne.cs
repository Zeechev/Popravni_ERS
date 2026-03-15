using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.NaplataServisi
{
    public class ServisPoslePodne : INaplataServis
    {
        private readonly IVoziloRepozitorijum vozilaRepo;
        private readonly IRacunZaNaplatuRepozitorijum racuniRepo;
        private readonly IDogadjajServis logger;

        public ServisPoslePodne(
            IVoziloRepozitorijum vozilaRepozitorijum,
            IRacunZaNaplatuRepozitorijum racuniRepozitorijum,
            IDogadjajServis loggerServis)
        {
            vozilaRepo = vozilaRepozitorijum;
            racuniRepo = racuniRepozitorijum;
            logger = loggerServis;
        }

        public Racun ZavrsiServisIIzdajRacun(long voziloId, string imeMehanicara)
        {
            var vozilo = vozilaRepo.PronadjiVoziloPoId(voziloId);
            if (vozilo == null || vozilo.Servisirano) return null;

            decimal cena = vozilo.ProcenjenaCenaUsluge * 1.10m; //m ovde da pretvorimo literal u dec. vr.
            vozilo.Servisirano = true;
            vozilaRepo.AzurirajVozilo(vozilo);

            var racun = new Racun(imeMehanicara, DateTime.Now, cena, voziloId);
            racuniRepo.DodajRacun(racun);

            logger.EvidentirajDogadjaj(TipEvidencije.INFO, $"Servis završen za vozilo {vozilo.Registracija}, račun izdat.");
            return racun;
        }

        public IEnumerable<Racun> PregledSvihRacuna() => racuniRepo.SviRacuni();
        public IEnumerable<Vozilo> PregledVozilaKojaCekajuServis() => vozilaRepo.VozilaKojaCekajuServis();
    }
}

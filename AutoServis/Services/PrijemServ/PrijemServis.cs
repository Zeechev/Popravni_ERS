using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System.Collections.Generic;
using System.Linq;

namespace Services.PrijemServisi
{
    public class PrijemServis : IPrijemServis
    {
        private readonly IVoziloRepozitorijum vozilaRepo;
        private readonly IDogadjajServis logger;

        public PrijemServis(IVoziloRepozitorijum repo, IDogadjajServis log)
        {
            vozilaRepo = repo;
            logger = log;
        }

        public Vozilo DodajVoziloNaServis(string regBroj, string marka, string model, TipVozila tip, decimal cena)
        {
            var postoji = vozilaRepo.PronadjiVoziloPoRegBroj(regBroj);
            if (postoji.Id != 0)
            {
                logger.EvidentirajDogadjaj(TipEvidencije.WARNING, $"Vozilo sa registarskim brojem {regBroj} već postoji.");
                return new Vozilo();
            }

            if (vozilaRepo.BrojVozilaKojaCekaju() >= 10)
            {
                logger.EvidentirajDogadjaj(TipEvidencije.WARNING, "Servis je pun, maksimalno 10 vozila.");
                return new Vozilo();
            }

            var novo = new Vozilo(regBroj, marka, model, tip, cena, false);
            var dodato = vozilaRepo.DodajVozilo(novo);

            logger.EvidentirajDogadjaj(
                dodato.Id != 0 ? TipEvidencije.INFO : TipEvidencije.ERROR,
                dodato.Id != 0 ? $"Vozilo {marka} {model} primljeno." : $"Neuspešan prijem vozila sa registarskim brojem:  {regBroj}."
            );

            return dodato;
        }

        public IEnumerable<Vozilo> PregledSvihVozila()
        {
            logger.EvidentirajDogadjaj(TipEvidencije.INFO, "Pregled svih vozila.");
            return vozilaRepo.SvaVozila();
        }
    }
}

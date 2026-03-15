using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface IVoziloRepozitorijum
    {
        Vozilo DodajVozilo(Vozilo vozilo);
        IEnumerable<Vozilo> SvaVozila();
        IEnumerable<Vozilo> VozilaKojaCekajuServis();
        bool AzurirajVozilo(Vozilo vozilo);
        Vozilo PronadjiVoziloPoId(long id);

        public Vozilo PronadjiVoziloPoRegBroj(string registarskiBroj);

        int BrojVozilaKojaCekaju();
    }
}

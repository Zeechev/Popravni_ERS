using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System.Collections.Generic;
using System.Linq;

namespace Database.Repozitorijumi
{
    public class VozilaRepozitorijum : IVoziloRepozitorijum
    {
        private readonly IBP baza;

        public VozilaRepozitorijum(IBP bazaPodataka)
        {
            baza = bazaPodataka;
        }

        public Vozilo DodajVozilo(Vozilo vozilo)
        {
            vozilo.Id = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            baza.Tabele.Vozila.Add(vozilo);
            baza.SacuvajPromene();
            return vozilo;
        }

        public Vozilo PronadjiVoziloPoId(long id)
        {
            return baza.Tabele.Vozila.FirstOrDefault(v => v.Id == id) ?? new Vozilo();
        }

        public IEnumerable<Vozilo> SvaVozila() => baza.Tabele.Vozila;

        public IEnumerable<Vozilo> VozilaKojaCekajuServis()
        {
            return baza.Tabele.Vozila.Where(v => !v.Servisirano);
        }

        public bool AzurirajVozilo(Vozilo vozilo)
        {
            var postojece = baza.Tabele.Vozila.FirstOrDefault(v => v.Id == vozilo.Id);
            if (postojece == null) return false;

            postojece.Marka = vozilo.Marka;
            postojece.Model = vozilo.Model;
            postojece.Registracija = vozilo.Registracija;
            postojece.ProcenjenaCenaUsluge = vozilo.ProcenjenaCenaUsluge;
            postojece.Servisirano = vozilo.Servisirano;
            postojece.Tip = vozilo.Tip;

            baza.SacuvajPromene();
            return true;
        }

        public Vozilo PronadjiVoziloPoRegBroj(string registarskiBroj)
        {
            return baza.Tabele.Vozila.FirstOrDefault(v => v.Registracija == registarskiBroj) ?? new Vozilo();
        }
        public int BrojVozilaKojaCekaju()
        {
            return baza.Tabele.Vozila.Count(v => !v.Servisirano);
        }
    }
}

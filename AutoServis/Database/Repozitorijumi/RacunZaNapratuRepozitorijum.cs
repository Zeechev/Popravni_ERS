using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System.Collections.Generic;
using System.Linq;

namespace Database.Repozitorijumi
{
    public class RacuniRepozitorijum : IRacunZaNaplatuRepozitorijum
    {
        private readonly IBP baza;

        public RacuniRepozitorijum(IBP bazaPodataka)
        {
            baza = bazaPodataka;
        }

        public Racun DodajRacun(Racun racun)
        {
            racun.Id = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            baza.Tabele.Racuni.Add(racun);
            baza.SacuvajPromene();
            return racun;
        }

        public IEnumerable<Racun> SviRacuni() => baza.Tabele.Racuni;

        public Racun PronadjiRacunPoId(long id)
        {
            return baza.Tabele.Racuni.FirstOrDefault(r => r.Id == id) ?? new Racun();
        }
    }
}

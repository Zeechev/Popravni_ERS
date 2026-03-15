using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System.Collections.Generic;
using System.Linq;

namespace Database.Repozitorijumi
{
    public class KorisniciRepozitorijum : IkorisnikRepozitorijum
    {
        private readonly IBP baza;

        public KorisniciRepozitorijum(IBP bazaPodataka)
        {
            baza = bazaPodataka;
        }

        public Korisnik DodajKorisnika(Korisnik korisnik)
        {
            if (baza.Tabele.Korisnici.Any(k => k.KorisnickoIme == korisnik.KorisnickoIme))
                return new Korisnik(); // vec postoji

            korisnik.Id = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            baza.Tabele.Korisnici.Add(korisnik);
            baza.SacuvajPromene();
            return korisnik;
        }

        public Korisnik PronadjiKorisnikaPoKorImenu(string korisnickoIme)
        {
            return baza.Tabele.Korisnici.FirstOrDefault(k => k.KorisnickoIme == korisnickoIme) ?? new Korisnik();
        }

        public IEnumerable<Korisnik> SviKorisnici() => baza.Tabele.Korisnici;
    }
}

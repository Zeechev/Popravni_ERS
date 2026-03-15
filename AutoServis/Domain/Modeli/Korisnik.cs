using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Korisnik
    {
        public long Id { get; set; }= 0;
        public string KorisnickoIme { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string ImePrezime { get; set; } =string.Empty;
        public UlogaKorisnika Uloga { get; set; }
        // public UlogaKorisnika Uloga { get; set; } = Uloga.Mehanicar; <-- ovde sam razlisljao da stavim da je default Mehanicar

        public Korisnik() { }
        public Korisnik(string kIme, string loz, string imePrz, UlogaKorisnika uloga)
        {
            KorisnickoIme = kIme;
            Lozinka = loz;
            ImePrezime = imePrz;
            Uloga = uloga;
        }
    }
}

using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using System;

namespace Prezentacija.Meniji
{
    public class GlavniMeni : IAutentifikacioniServis
    {
        private readonly IkorisnikRepozitorijum _korisniciRepozitorijum;
        private readonly IDogadjajServis _loggerServis;

        public GlavniMeni(IkorisnikRepozitorijum korisniciRepozitorijum, IDogadjajServis loggerServis)
        {
            _korisniciRepozitorijum = korisniciRepozitorijum;
            _loggerServis = loggerServis;
        }

        // Metoda koja vraća tuple: (uspeh logina, Korisnik objekat)
        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {
            // Pronađi korisnika po korisničkom imenu
            Korisnik pronadjen = _korisniciRepozitorijum.PronadjiKorisnikaPoKorImenu(korisnickoIme);

            // Ako korisnik postoji i lozinka je tačna
            if (pronadjen != null && pronadjen.Lozinka == lozinka)
            {
                _loggerServis.EvidentirajDogadjaj(
                    TipEvidencije.INFO,
                    $"Korisnik {korisnickoIme} je uspešno prijavljen."
                );

                return (true, pronadjen);
            }
            else
            {
                _loggerServis.EvidentirajDogadjaj(
                    TipEvidencije.WARNING,
                    $"Pokušaj prijave korisnika {korisnickoIme} nije uspeo."
                );

                return (false, new Korisnik()); // vraćamo praznog korisnika ako nije uspešno
            }
        }
    }
}
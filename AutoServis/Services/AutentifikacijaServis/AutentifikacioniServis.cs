using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;

namespace Services.AutenftikacioniServisi
{
    public class AutentifikacioniServis : IAutentifikacioniServis
    {
        IkorisnikRepozitorijum korisniciRepozitorijum;
        IDogadjajServis loggerServis;

        public AutentifikacioniServis(IkorisnikRepozitorijum repo, IDogadjajServis logger)
        {
            korisniciRepozitorijum = repo;
            loggerServis = logger;
        }

        public (bool, Korisnik) Prijava(string korisnickoIme, string lozinka)
        {
            Korisnik pronadjen = korisniciRepozitorijum.PronadjiKorisnikaPoKorImenu(korisnickoIme);

            if (pronadjen.KorisnickoIme != string.Empty && pronadjen.Lozinka == lozinka)
            {
                loggerServis.EvidentirajDogadjaj(TipEvidencije.INFO, $"Korisnik **{korisnickoIme}** je prijavljen!");
                return (true, pronadjen);
            }
            else
            {
                loggerServis.EvidentirajDogadjaj(TipEvidencije.WARNING, $"Korisnik **{korisnickoIme}** nije uspesno prijavljen!");
                return (false, new Korisnik());
            }
        }
    }
}
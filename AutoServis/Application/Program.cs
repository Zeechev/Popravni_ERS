using Database.BazaPodataka;
using Database.Repozitorijumi;
using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Services.AutenftikacioniServisi;
using Prezentacija.Meniji;
using Services.LoggerServisi;
using Services.NaplataServisi;
using Services.PrijemServisi;
using System;
using System.Linq;

namespace AutoServisApp
{
    public class Program
    {
        public static void Main()
        {
            
            IBP baza = new JsonBP();

            IkorisnikRepozitorijum korisniciRepo = new KorisniciRepozitorijum(baza);
            IVoziloRepozitorijum vozilaRepo = new VozilaRepozitorijum(baza);
            IRacunZaNaplatuRepozitorijum racuniRepo = new RacuniRepozitorijum(baza);

            
            IDogadjajServis logger = new LoggerServis();
            IAutentifikacioniServis autentifikacijaServis = new AutentifikacioniServis(korisniciRepo, logger);
            IPrijemServis prijemServis = new PrijemServis(vozilaRepo, logger);

            
            if (!korisniciRepo.SviKorisnici().Any())
            {
                korisniciRepo.DodajKorisnika(new Korisnik("ranko", "ranke123", "ranko dabrovic", UlogaKorisnika.Menadzer));
                korisniciRepo.DodajKorisnika(new Korisnik("mario", "vreco123", "Mario Vreco", UlogaKorisnika.Mehanicar));
                korisniciRepo.DodajKorisnika(new Korisnik("aleksandar", "radnaskela123", "Aleksandar Despotovic", UlogaKorisnika.Mehanicar));
            }

           
            if (!vozilaRepo.SvaVozila().Any())
            {
                vozilaRepo.DodajVozilo(new Vozilo("BG-852-PL", "Honda", "Civic", TipVozila.Putnicko, 9500, false));
                vozilaRepo.DodajVozilo(new Vozilo("NI-741-KJ", "Fiat", "Ducato", TipVozila.Teretno, 14000, false));
                vozilaRepo.DodajVozilo(new Vozilo("NS-369-RT", "Kawasaki", "Ninja 650", TipVozila.Motocikl, 7000, false));
                vozilaRepo.DodajVozilo(new Vozilo("KR-258-ZX", "Toyota", "Corolla", TipVozila.Putnicko, 8800, false));
                vozilaRepo.DodajVozilo(new Vozilo("SU-963-PL", "Mercedes", "Sprinter", TipVozila.Teretno, 16000, false));
                vozilaRepo.DodajVozilo(new Vozilo("NS-482-KM", "Yamaha", "R1", TipVozila.Motocikl, 12000, false));
            }

           



            Console.WriteLine("******************************** AUTOSERVIS ********************************");
            Console.WriteLine("                  Aplikacija za upravljanje autoservisom ");
            Console.WriteLine("****************************************************************************\n");


            
            GlavniMeni am = new GlavniMeni(korisniciRepo, logger);

           
            Korisnik prijavljen = null!;
            bool uspesno = false;

            while (!uspesno)
            {
                Console.Write("Korisničko ime: ");
                string korisnickoIme = Console.ReadLine() ?? "";
                Console.Write("Lozinka: ");
                string lozinka = Console.ReadLine() ?? "";

                (uspesno, prijavljen) = am.Prijava(korisnickoIme, lozinka);

                if (!uspesno)
                    Console.WriteLine("Neispravno korisničko ime ili lozinka. Pokušajte ponovo.\n");
            }

            Console.Clear();
            Console.WriteLine($"Prijavljeni ste: {prijavljen.ImePrezime} ({prijavljen.Uloga})\n");

            
            int sat = DateTime.Now.Hour;
            INaplataServis naplataServis;

            if (sat >= 8 && sat < 12)
            {
                naplataServis = new ServisPrePodne(vozilaRepo, racuniRepo, logger);
                Console.WriteLine("Trenutno je PRVA SMENA (8:00 - 12:00) - Popust 15%");
            }
            else
            {
                naplataServis = new ServisPoslePodne(vozilaRepo, racuniRepo, logger);
                Console.WriteLine("Trenutno je DRUGA SMENA (12:00 - 16:00) - Porez 10%");
            }

            
            if (prijavljen.Uloga == UlogaKorisnika.Menadzer)
            {
                MenadzerMeni meni = new MenadzerMeni(prijemServis, naplataServis, prijavljen);
                meni.PrikaziMeni();
            }
            else
            {
                MehanicarMeni meni = new MehanicarMeni(naplataServis, prijavljen);
                meni.PrikaziMeni();
            }

            Console.WriteLine("\nHvala što ste koristili sistem autoservisa. Doviđenja!");
        }
    }
}
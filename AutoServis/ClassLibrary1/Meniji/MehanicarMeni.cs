using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Modeli;
using Domain.Servisi;

namespace Prezentacija.Meniji
{
    public class MehanicarMeni
    {
        private readonly INaplataServis _naplataServis;
        private readonly Korisnik _korisnik;

        public MehanicarMeni(INaplataServis naplataServis, Korisnik korisnik)
        {
            _naplataServis = naplataServis;
            _korisnik = korisnik;
        }

        public void PrikaziMeni()
        {
            Console.WriteLine("\n************************************** MENI MEHANIČARA **************************************");

            bool kraj = false;
            while (!kraj)
            {
                Console.WriteLine("\n1. Pregled vozila koja čekaju servis");
                Console.WriteLine("2. Završi servis i izdaj račun");
                Console.WriteLine("3. Odjavi se");
                Console.Write("Opcija: ");
                string? opcija = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(opcija))
                    continue;

                switch (opcija.Trim())
                {
                    case "1":
                        PregledVozilaKojaCekaju();
                        break;
                    case "2":
                        ZavrsiServis();
                        break;
                    case "3":
                        kraj = true;
                        break;
                    default:
                        Console.WriteLine("Nepoznata opcija. Pokušajte ponovo.");
                        break;
                }
            }
        }

        private void PregledVozilaKojaCekaju()
        {
            Console.WriteLine("\n************************************** VOZILA KOJA ČEKAJU SERVIS **************************************");

            var vozila = _naplataServis.PregledVozilaKojaCekajuServis().ToList();
            if (!vozila.Any())
            {
                Console.WriteLine("Trenutno nema vozila koja čekaju servis.");
                return;
            }

            
            Console.WriteLine("{0,-12} {1,-15} {2,-12} {3,-15} {4,-10} {5,-12} {6}",
                              "ID", "Registracija", "Marka", "Model", "Tip", "ProcenaCena", "Servisirano");

            
            foreach (var v in vozila)
            {
                Console.WriteLine("{0,-12} {1,-15} {2,-12} {3,-15} {4,-10} {5,-12} {6}",
                                  v.Id, v.Registracija, v.Marka, v.Model, v.Tip, v.ProcenjenaCenaUsluge, v.Servisirano);
            }

            Console.WriteLine(new string('*', 100));
        }

        private void ZavrsiServis()
        {
            var vozila = _naplataServis.PregledVozilaKojaCekajuServis().ToList();

            if (!vozila.Any())
            {
                Console.WriteLine("\nNema vozila koja čekaju servis.");
                return;
            }

            Console.WriteLine("\nVozila koja čekaju servis:");
            for (int i = 0; i < vozila.Count; i++)
                Console.WriteLine($"{vozila[i].Id}. {vozila[i].Marka} {vozila[i].Model} (reg: {vozila[i].Registracija})");

            Console.Write("\nUnesite ID vozila za koje završavate servis: ");
            if (!long.TryParse(Console.ReadLine(), out long voziloId))
            {
                Console.WriteLine("Nevažeći ID vozila.");
                return;
            }

            Racun racun = _naplataServis.ZavrsiServisIIzdajRacun(voziloId, _korisnik.ImePrezime);

            if (racun != null && racun.Id != 0)
            {
                Console.WriteLine("\nServis uspešno završen!");
                Console.WriteLine($"Mehaničar: {racun.ImeMehanicara}");
                Console.WriteLine($"Datum i vreme: {racun.DatumVreme:dd.MM.yyyy HH:mm}");
                Console.WriteLine($"Ukupan iznos: {racun.UkupanIznos:F2} RSD");
            }
            else
            {
                Console.WriteLine("Neuspešno završavanje servisa. Proverite ID vozila.");
            }
        }
    }
}
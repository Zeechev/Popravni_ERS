using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Prezentacija.Meniji
{
    public class MenadzerMeni
    {
        private readonly IPrijemServis _prijemServis;
        private readonly INaplataServis _naplataServis;
        private readonly Korisnik _korisnik;

        public MenadzerMeni(IPrijemServis prijemServis, INaplataServis naplataServis, Korisnik korisnik)
        {
            _prijemServis = prijemServis;
            _naplataServis = naplataServis;
            _korisnik = korisnik;
        }

        public void PrikaziMeni()
        {
            Console.WriteLine("\n************************************** MENI MENADŽERA **************************************");

            bool kraj = false;
            while (!kraj)
            {
                Console.WriteLine("\n1. Dodaj novo vozilo na servis");
                Console.WriteLine("2. Pregled svih vozila");
                Console.WriteLine("3. Pregled svih računa");
                Console.WriteLine("4. Odjavi se");
                Console.Write("Opcija: ");
                string? opcija = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(opcija))
                    continue;

                switch (opcija.Trim())
                {
                    case "1":
                        DodajNovoVozilo();
                        break;
                    case "2":
                        PregledSvihVozila();
                        break;
                    case "3":
                        PregledSvihRacuna();
                        break;
                    case "4":
                        kraj = true;
                        break;
                    default:
                        Console.WriteLine("Nepoznata opcija. Pokušajte ponovo.");
                        break;
                }
            }
        }

        private void DodajNovoVozilo()
        {
            Console.WriteLine("\n--- Dodavanje vozila na servis ---");

            Console.Write("Registracija: ");
            string reg = Console.ReadLine() ?? "";

            Console.Write("Marka: ");
            string marka = Console.ReadLine() ?? "";

            Console.Write("Model: ");
            string model = Console.ReadLine() ?? "";

            Console.Write("Tip vozila (Putnicko, Teretno, Motocikl): ");
            if (!Enum.TryParse(Console.ReadLine(), true, out TipVozila tip))
            {
                Console.WriteLine("Nevažeći tip vozila.");
                return;
            }

            Console.Write("Procena cene usluge: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cena))
            {
                Console.WriteLine("Nevažeća cena.");
                return;
            }

            // Dodavanje vozila na servis
            Vozilo dodatoVozilo = _prijemServis.DodajVoziloNaServis(reg, marka, model, tip, cena);

            if (dodatoVozilo != null && dodatoVozilo.Id != 0)
                Console.WriteLine("Vozilo uspešno dodato na servis.");
            else
                Console.WriteLine("Neuspešno dodavanje vozila. Maksimalno 10 vozila na servisu.");
        }

        private void PregledSvihVozila()
        {
            Console.WriteLine("\n************************************** SVA VOZILA NA SERVISU **************************************");

            var vozila = _prijemServis.PregledSvihVozila().ToList();
            if (!vozila.Any())
            {
                Console.WriteLine("Nema vozila u evidenciji.");
                return;
            }

            // Header sa dovoljno velikim kolonama
            Console.WriteLine("{0,-12} {1,-14} {2,-12} {3,-18} {4,-12} {5,-16} {6,-12}",
                              "ID", "Registracija", "Marka", "Model", "Tip", "ProcenjenaCena", "Servisirano");

            // Ispis svakog vozila sa istom širinom kolona
            foreach (var v in vozila)
            {
                Console.WriteLine("{0,-12} {1,-14} {2,-12} {3,-18} {4,-12} {5,-16:F2} {6,-12}",
                                  v.Id,
                                  v.Registracija,
                                  v.Marka,
                                  v.Model,
                                  v.Tip,
                                  v.ProcenjenaCenaUsluge,
                                  v.Servisirano);
            }

            Console.WriteLine(new string('*', 100));
        }

        private void PregledSvihRacuna()
        {
            Console.WriteLine("\n************************************** SVI RAČUNI **************************************");
            var racuni = _naplataServis.PregledSvihRacuna().ToList();

            if (!racuni.Any())
            {
                Console.WriteLine("Nema izdatih računa.");
                return;
            }

            Console.WriteLine("ID\tMehaničar\tDatum\tUkupanIznos\tID Vozila");
            foreach (var r in racuni)
                Console.WriteLine($"{r.Id}\t{r.ImeMehanicara}\t{r.DatumVreme:dd.MM.yyyy HH:mm}\t{r.UkupanIznos:F2}\t{r.voziloId}");
            Console.WriteLine(new string('*', 80));
        }
    }
}
using Domain.Enumeracije;
using Domain.Servisi;
using System;
using System.IO;

namespace Services.LoggerServisi
{
    public class LoggerServis : IDogadjajServis
    {
        private readonly string _putanja;

        // Konstruktor sa opcionalnom putanjom fajla
        public LoggerServis(string putanja = "autoservis_log.txt")
        {
            _putanja = putanja;
        }

        // Evidentira događaj u fajl
        public void EvidentirajDogadjaj(TipEvidencije tip, string poruka)
        {
            try
            {
                using StreamWriter sw = new(_putanja, append: true);
                sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {tip} -> {poruka}\n\n");
            }
            catch
            {
               //void
            }
        }
    }
}


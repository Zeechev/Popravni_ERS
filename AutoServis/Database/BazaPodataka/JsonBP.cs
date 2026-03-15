using Domain.BazaPodataka;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace Database.BazaPodataka
{
    public class JsonBP : IBP
    {
 
        public TBP Tabele { get; set; }

        // konstruktor koji ucitava postojeće podatke ili kreira prazne tabele
        public JsonBP()
        {
            try
            {
                if (File.Exists("podaci.json"))
                {
                    string jsonSadrzaj = File.ReadAllText("podaci.json");
                    Tabele = JsonConvert.DeserializeObject<TBP>(jsonSadrzaj)
                             ?? new TBP();
                }
                else
                {
                    Tabele = new TBP();
                }
            }
            catch
            {
                // ako dodje do gresske pri ucitavanju, kreiraj prazne tabele
                Tabele = new TBP();
            }
        }



        // cuvanje promena nazad u JSON fajl
        public bool SacuvajPromene()
        {
            try
            {
                string jsonSadrzaj = JsonConvert.SerializeObject(Tabele, new JsonSerializerSettings
                {
                    Formatting = Newtonsoft.Json.Formatting.Indented, 
                    ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                });

                File.WriteAllText("podaci.json", jsonSadrzaj);
                return true;
            }
            catch
            {
          
                return false;
            }
        }
    }
}

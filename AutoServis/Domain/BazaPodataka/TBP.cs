using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.BazaPodataka
{
    public class TBP
    {
        public TBP() { }


        public List<Korisnik> Korisnici { get; set; } = new();
        public List<Vozilo> Vozila { get; set; } = new();
        public List<Racun> Racuni { get; set; } = new();
    }
}

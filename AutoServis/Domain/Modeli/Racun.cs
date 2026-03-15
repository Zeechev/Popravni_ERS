using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{

    public class Racun
    {
        public long Id { get; set; } = 0;
        public string ImeMehanicara { get; set; } = string.Empty;
        public DateTime DatumVreme { get; set; }
        public decimal UkupanIznos { get; set; } = 0;
        public long voziloId { get; set; } = 0;


        public Racun() { }

        public Racun(string imeMehanicara, DateTime datum, decimal iznos, long IDVozila)
        {
            ImeMehanicara = imeMehanicara;
            DatumVreme = datum;
            UkupanIznos = iznos;
            voziloId = IDVozila;
        }
    }
}

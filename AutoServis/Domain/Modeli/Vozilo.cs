using Domain.Enumeracije;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modeli
{
    public class Vozilo
    {
        
        public long Id { get; set; }
        public string Registracija { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public TipVozila Tip { get; set; }
        public decimal ProcenjenaCenaUsluge { get; set; } = 0;
        public bool Servisirano { get; set; } = false;

        public Vozilo() { }

        public Vozilo(string reg, string marka, string model, TipVozila tip, decimal procCenaUsluge, bool servisirano)
        {
            
            Registracija = reg;
            Marka = marka;
            Model = model;
            Tip = tip;
            ProcenjenaCenaUsluge = procCenaUsluge;
            Servisirano = servisirano;
        }
    }
}

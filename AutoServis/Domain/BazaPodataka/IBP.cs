using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.BazaPodataka
{
    public interface IBP
    {
        public TBP Tabele { get; set; }
        public bool SacuvajPromene();
    }

}

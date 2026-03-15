using Domain.Enumeracije;
using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Servisi
{
    public interface IDogadjajServis
    {
        void EvidentirajDogadjaj(TipEvidencije tip, string poruka);
    }
}

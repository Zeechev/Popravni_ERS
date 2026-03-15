using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Modeli;

namespace Domain.Repozitorijumi
{
    public interface IRacunZaNaplatuRepozitorijum
    {
        Racun DodajRacun(Racun racun);
        Racun PronadjiRacunPoId(long id);
        IEnumerable<Racun> SviRacuni();
    }
}

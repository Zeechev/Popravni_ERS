using Domain.Modeli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repozitorijumi
{
    public interface IkorisnikRepozitorijum
    {
        Korisnik DodajKorisnika(Korisnik korisnik);

        Korisnik PronadjiKorisnikaPoKorImenu(string korisnickoIme);

        IEnumerable<Korisnik> SviKorisnici();
    }
}

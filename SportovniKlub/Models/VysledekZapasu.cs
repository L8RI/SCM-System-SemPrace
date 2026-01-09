using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Models
{
    public enum KonecnyVysledek
    {
        Vyhra,
        Porazka,
        Remiza,
        Zruseno
    }

    public class VysledekZapasu
    {
        public int Id { get; set; } 
        public KonecnyVysledek KonecnyVysledek { get; set; }
        public string? SkoreTym1 { get; set; }
        public string? SkoreTym2{ get; set; }

        public VysledekZapasu(int id, KonecnyVysledek konecnyVysledek, string? skoreTym1, string? skoreTym2)
        {
            Id = id;
            KonecnyVysledek = konecnyVysledek;
            SkoreTym1 = skoreTym1;
            SkoreTym2 = skoreTym2;
        }
    }
}

using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Models
{
    public class Uzivatel
    {
        public int Id { get; set; } 
        public string PrihlasovaciJmeno { get; set; }
        public string HashovaneHeslo { get; set; }
        public string SaltHeslo { get; set; }
        public Role Role { get; set; }
        public int? OsobaId { get; set; }

        public Uzivatel(int id, string prihlasovaciJmeno, string hashovaneHeslo, string saltHeslo, Role role, int? osobaId)
        {
            Id = id;
            PrihlasovaciJmeno = prihlasovaciJmeno;
            HashovaneHeslo = hashovaneHeslo;
            SaltHeslo = saltHeslo;
            this.Role = role;
            OsobaId = osobaId;
        }
    }
}

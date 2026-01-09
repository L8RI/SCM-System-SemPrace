using SportovniKlub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class TrenerDTO
    {
        public int Id { get; set; }
        public int Zkusenost { get; set; }
        public OsobaDTO Osoba { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Models
{
    public class BinarniObsah
    {
        public int Id { get; set; }
        public string NazevSouboru { get; set; }
        public string PriponaSouboru { get; set; }
        public string MimeTyp { get; set; }
        public byte[] Obsah { get; set; }

        public DateTime DatumNahrani { get; set; }
        public DateTime? DatumModifikace { get; set; }

        public string? VytvorilUzivatel { get; set; }
        public string? ModifikovalUzivatel { get; set; }

        public string OperacePosledni { get; set; }
        public string? AutorRole { get; set; }
        public string? AutorCeleJmeno { get; set; }
    }
}

using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Mappers
{
    public interface IOsobyMapper
    {
        public OsobaDTO ToDTO(Osoba osoba);

        public Osoba ToEntity(OsobaDTO dto);
    }
}

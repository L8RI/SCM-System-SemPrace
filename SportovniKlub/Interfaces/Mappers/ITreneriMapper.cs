using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Mappers
{
    public interface ITreneriMapper
    {
        public TrenerDTO ToDTO(Trener trener);
        public Trener ToEntity(TrenerDTO dto);
        public Osoba ToOsoba(TrenerDTO dto);
    }
}

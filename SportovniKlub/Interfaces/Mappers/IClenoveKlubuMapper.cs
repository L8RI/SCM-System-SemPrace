using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Mappers
{
    public interface IClenoveKlubuMapper
    {
        public ClenKlubuDTO ToDTO(ClenKlubu c);

        public ClenKlubu ToEntity(ClenKlubuDTO dto);

        public Osoba ToOsoba(ClenKlubuDTO dto);
    }
}

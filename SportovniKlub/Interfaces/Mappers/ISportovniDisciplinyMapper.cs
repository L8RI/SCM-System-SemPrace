using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Interfaces.Mappers
{
    public interface ISportovniDisciplinyMapper
    {
        public SportovniDisciplinaDTO ToDTO(SportovniDisciplina sportovniDisciplina);

        public SportovniDisciplina ToEntity(SportovniDisciplinaDTO sportovniDisciplinaDTO);
    }
}

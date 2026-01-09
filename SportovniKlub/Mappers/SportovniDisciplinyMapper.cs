using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Mappers
{
    internal class SportovniDisciplinyMapper : ISportovniDisciplinyMapper
    {
        public SportovniDisciplinaDTO ToDTO(SportovniDisciplina sportovniDisciplina)
        {
            return new SportovniDisciplinaDTO
            {
                Id = sportovniDisciplina.SportovniDisciplinaId,
                Nazev = sportovniDisciplina.Nazev
            };
        }

        public SportovniDisciplina ToEntity(SportovniDisciplinaDTO sportovniDisciplinaDTO)
        {
            return new SportovniDisciplina
                (
                sportovniDisciplinaDTO.Id,
                sportovniDisciplinaDTO.Nazev
                );
        }
    }
}

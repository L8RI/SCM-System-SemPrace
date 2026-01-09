using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Mappers
{
    public class SoutezeMapper : ISoutezeMapper
    {
        public SoutezDTO ToDTO(Soutez soutez)
        {
            return new SoutezDTO
            {
                Id = soutez.Id,
                Nazev = soutez.Nazev,
                CenaId = soutez.CenaId,
                CenaCastka = soutez.Cena?.Castka ?? 0,
                TrofejFlag = soutez.Cena.TrofejFlag,
                SportovniDisciplinaId = soutez.SportovniDisciplinaId,
                SportovniDisciplinaNazev = soutez.SportovniDisciplina?.Nazev ?? ""
            };
        }

        public Soutez ToEntity(SoutezDTO dto)
        {
            return new Soutez(
                dto.Id,
                dto.Nazev,
                dto.CenaId,
                dto.SportovniDisciplinaId
            );
        }
    }
}

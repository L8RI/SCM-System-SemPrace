using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Mappers
{
    public class OsobyMapper : IOsobyMapper
    {
        public OsobaDTO ToDTO(Osoba osoba)
        {
            return new OsobaDTO
            {
                OsobaId = osoba.OsobaId,
                Jmeno = osoba.Jmeno,
                Prijmeni = osoba.Prijmeni,
                DatumNarozeni = osoba.DatumNarozeni,
                Mail = osoba.Mail,
                TypOsoby = osoba.TypOsoby,
                SportovniDisciplinaId = osoba.SportovniDisciplinaId,
                SportovniDisciplinaNazev = osoba.SportovniDisciplina.Nazev ?? ""
            };
        }

        public Osoba ToEntity(OsobaDTO dto)
        {
            return new Osoba(
                dto.OsobaId,
                dto.Jmeno,
                dto.Prijmeni,
                dto.DatumNarozeni,
                dto.Mail,
                dto.TypOsoby,
                dto.SportovniDisciplinaId
            );
        }
    }
}

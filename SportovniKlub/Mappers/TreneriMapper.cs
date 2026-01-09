using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Mappers
{
    public class TreneriMapper : ITreneriMapper
    {
        public TrenerDTO ToDTO(Trener trener)
        {
            return new TrenerDTO
            {
                Id = trener.Osoba.OsobaId,
                Zkusenost = trener.Zkusenost,
                Osoba = new OsobaDTO
                {
                    OsobaId = trener.Osoba.OsobaId,
                    Jmeno = trener.Osoba.Jmeno,
                    Prijmeni = trener.Osoba.Prijmeni,
                    DatumNarozeni = trener.Osoba.DatumNarozeni,
                    Mail = trener.Osoba.Mail,
                    SportovniDisciplinaId = trener.Osoba.SportovniDisciplinaId,
                    SportovniDisciplinaNazev = trener.Osoba.SportovniDisciplina?.Nazev
                }
            };
        }

        public Trener ToEntity(TrenerDTO dto)
        {
            var osoba = new Osoba
            {
                OsobaId = dto.Osoba.OsobaId,
                Jmeno = dto.Osoba.Jmeno,
                Prijmeni = dto.Osoba.Prijmeni,
                DatumNarozeni = dto.Osoba.DatumNarozeni,
                Mail = dto.Osoba.Mail,
                TypOsoby = 'T',
                SportovniDisciplinaId = dto.Osoba.SportovniDisciplinaId
            };

            return new Trener(osoba, dto.Zkusenost);
        }

        public Osoba ToOsoba(TrenerDTO dto)
        {
            return new Osoba
            {
                OsobaId = dto.Osoba.OsobaId,
                Jmeno = dto.Osoba.Jmeno,
                Prijmeni = dto.Osoba.Prijmeni,
                DatumNarozeni = dto.Osoba.DatumNarozeni,
                Mail = dto.Osoba.Mail,
                TypOsoby = 'T',
                SportovniDisciplinaId = dto.Osoba.SportovniDisciplinaId
            };
        }
    }
}

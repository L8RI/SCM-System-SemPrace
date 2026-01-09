using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Mappers
{
    public class ClenoveKlubuMapper : IClenoveKlubuMapper
    {
        public ClenKlubuDTO ToDTO(ClenKlubu c)
        {
            return new ClenKlubuDTO
            {
                Id = c.OsobaId,
                DatumRegistrace = c.DatumRegistrace,
                TymId = c.TymId,
                Body = c.Body,

                TymName = c.Tym?.NazevTymu,

                Osoba = new OsobaDTO
                {
                    OsobaId = c.OsobaId,
                    Jmeno = c.Jmeno,
                    Prijmeni = c.Prijmeni,
                    DatumNarozeni = c.DatumNarozeni,
                    Mail = c.Mail,
                    SportovniDisciplinaId = c.SportovniDisciplinaId,
                    SportovniDisciplinaNazev = c.SportovniDisciplina?.Nazev
                }
            };
        }

        public ClenKlubu ToEntity(ClenKlubuDTO dto)
        {
            return new ClenKlubu
            {
                OsobaId = dto.Osoba.OsobaId,
                Jmeno = dto.Osoba.Jmeno,
                Prijmeni = dto.Osoba.Prijmeni,
                DatumNarozeni = dto.Osoba.DatumNarozeni,
                Mail = dto.Osoba.Mail,
                SportovniDisciplinaId = dto.Osoba.SportovniDisciplinaId,

                DatumRegistrace = dto.DatumRegistrace,
                TymId = dto.TymId,
                Body = dto.Body
            };
        }

        public Osoba ToOsoba(ClenKlubuDTO dto)
        {
            return new Osoba
            {
                OsobaId = dto.Osoba.OsobaId,
                Jmeno = dto.Osoba.Jmeno,
                Prijmeni = dto.Osoba.Prijmeni,
                DatumNarozeni = dto.Osoba.DatumNarozeni,
                Mail = dto.Osoba.Mail,
                TypOsoby = 'C',
                SportovniDisciplinaId = dto.Osoba.SportovniDisciplinaId
            };
        }
    }
}

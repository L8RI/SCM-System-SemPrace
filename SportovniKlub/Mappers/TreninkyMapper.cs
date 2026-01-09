using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;
using SportovniKlub.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SportovniKlub.Mappers
{
    public class TreninkyMapper : ITreninkyMapper
    {
        public TreninkDTO ToDTO(Trenink trenink)
        {
            return new TreninkDTO
            {
                TreninkID = trenink.TreninkID,
                TrenerId = trenink.TrenerID,
                TrenerPrijmeni = trenink.Trener?.Osoba?.Prijmeni ?? "",
                Datum = trenink.Datum,
                Disciplina = trenink.SportDisciplina?.Nazev ?? "",
                DisciplinaId = trenink.SportDisciplinaId,
                TypTreninkuNazev = trenink.TypTreninkuNazev?.Nazev ?? "",
                TypTreninkuId = trenink.TypTreninkuID
            };
        }

        public Trenink ToEntity(TreninkDTO dto)
        {
            return new Trenink
            (
                dto.TreninkID,
                dto.TrenerId,
                dto.Datum,
                dto.DisciplinaId,
                dto.TypTreninkuId
            );
        }
    }

}

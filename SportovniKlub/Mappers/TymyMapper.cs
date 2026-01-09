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
    internal class TymyMapper : ITymyMapper
    {
        public TymDTO ToDTO(Tym tym)
        {
            return new TymDTO
            {
                TymID = (int)tym.TymID,
                NazevTymu = tym.NazevTymu,
                PocetHracu = tym.PocetHracu,
                Plat = tym.Plat,
                PocetTrofeju = tym.PocetTrofeju,
                VyseOdmen = tym.VyseOdmen,
                SportovniDisciplinaNazev = tym.SportovniDisciplina?.Nazev ?? "",
                SportovniDisciplinaId = tym.SportovniDisciplinaId,
                SponzorNazev = tym.Sponzor?.Nazev ?? "",
                SponzorId = tym.SponzorId ?? null,
                TrenerId = tym.TrenerId,
                TrenerPrijmeni = tym.Trener.Osoba.Prijmeni ?? ""
            };
        }


        public Tym ToEntity(TymDTO dto)
        {
            return new Tym(
                dto.TymID,
                dto.NazevTymu,
                dto.PocetHracu,
                dto.Plat,
                dto.PocetTrofeju,
                dto.VyseOdmen,
                dto.SportovniDisciplinaId,
                dto?.SponzorId,
                dto.TrenerId
            );
        }
    }
}

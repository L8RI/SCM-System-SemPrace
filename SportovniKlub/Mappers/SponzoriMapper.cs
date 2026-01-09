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
    public class SponzoriMapper : ISponzoriMapper
    {

        /*
        public TrenerDTO ToDTO(Trener trener)
        {
            return new TrenerDTO
            {
                TrenerPrijmeni = trener.Osoba.Prijmeni,
                Zkusenost = trener.Zkusenost
            };
        }

        public Trener ToEntity(TrenerDTO dto)
        {
            throw new NotImplementedException(); 
        }  

         */
        public SponzorDTO ToDTO(Sponzor sponzor)
        {
            return new SponzorDTO
            {
                Id = sponzor.SponzorId,
                Nazev = sponzor.Nazev
            };
        }

        public Sponzor ToEntity(SponzorDTO dto)
        {
            return new Sponzor
                (
                dto.Id,
                dto.Nazev
                );
        }
    }
}

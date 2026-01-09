using SportovniKlub.Interfaces.Mappers;
using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Mappers
{
    public class ZapasyMapper : IZapasyMapper
    {
        public ZapasDTO ToDTO(Zapas zapas)
        {
            return new ZapasDTO
            {
                ZapasId = zapas.ZapasId,
                Souper = zapas.Souper,
                Datum = zapas.Datum,
                TymId = zapas.TymId,
                TymNazev = zapas.Tym?.NazevTymu ?? "",
                SoutezId = zapas.SoutezId,
                SoutezNazev = zapas.Soutez?.Nazev ?? ""
            };
        }

        public Zapas ToEntity(ZapasDTO dto)
        {
            return new Zapas(
                dto.ZapasId,
                dto.Souper,
                dto.Datum,
                dto.TymId,
                dto.SoutezId
            );
        }
    }
}

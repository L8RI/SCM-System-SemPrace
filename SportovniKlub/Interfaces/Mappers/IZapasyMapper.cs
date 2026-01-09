using SportovniKlub.Models;
using SportovniKlub.ModelsDTO;

namespace SportovniKlub.Interfaces.Mappers
{
    public interface IZapasyMapper
    {
        ZapasDTO ToDTO(Zapas zapas);
        Zapas ToEntity(ZapasDTO dto);
    }
}

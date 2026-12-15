using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Models._Wspolne;

namespace indigoERP.Service.Interfaces._Slownik
{
    public interface IDaneFirmaAdresService
    {
        Task<IEnumerable<DaneFirmaAdresDto>> SelectByFirma(int stfID);
        Task<IEnumerable<LookupDto>> SelectAdresTypLookup();
        Task<IEnumerable<LookupDto>> SelectMiejscowoscLookup(string fraza);
        Task<IEnumerable<LookupDto>> SelectPocztaLookup(string fraza);
        Task<ResponseMessage> Insert(DaneFirmaAdresDto adres);
        Task<ResponseMessage> Update(int fadID, DaneFirmaAdresDto adres);
        Task<ResponseMessage> Delete(int fadID);
    }
}
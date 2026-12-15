using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Models._Wspolne;

namespace indigoERP.Service.Interfaces._Slownik
{
    public interface IDaneFirmaKontaktService
    {
        Task<IEnumerable<DaneFirmaKontaktDto>> SelectByFirma(int stfID);
        Task<IEnumerable<TypKontaktLookupDto>> SelectTypKontaktLookup();
        Task<ResponseMessage> Insert(DaneFirmaKontaktDto kontakt);
        Task<ResponseMessage> Update(int fkoID, DaneFirmaKontaktDto kontakt);
        Task<ResponseMessage> Delete(int fkoID);
    }
}
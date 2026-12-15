using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Models._Wspolne;

namespace indigoERP.Service.Interfaces._Slownik
{
    public interface IDaneFirmaService
    {
        Task<IEnumerable<DaneFirmaDto>> Select(string stfStatus);
        Task<DaneFirmaDto?> Get(int stfID);
        Task<ResponseMessage> Insert(DaneFirmaDto firma);
        Task<ResponseMessage> Update(int stfID, DaneFirmaDto firma);
    }
}
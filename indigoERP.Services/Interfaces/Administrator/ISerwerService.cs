using indigoERP.Domain.ViewModels._Administracja;

namespace indigoERP.Service.Interfaces._Administrator
{
    public interface ISerwerService
    {
        Task<SerwerInfoViewModel?> GetInfo();
    }
}
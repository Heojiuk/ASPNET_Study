using DataAccessLayer.Models;

namespace DataAccessLayer.Mappers
{
    public interface ISQLHelper_LoginMapper
    {
        Task<USER> Create(USER user);
        Task<List<USER>> GetAll();

    }
}
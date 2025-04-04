using FinSharkApi.Models;

namespace FinSharkApi.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync();
    }
}

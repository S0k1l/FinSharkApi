using FinSharkApi.Models;

namespace FinSharkApi.Interfaces
{
    public interface IFMPService
    {
        Task<Stock> FindStockBySymbolAsync(string symbol);
    }
}

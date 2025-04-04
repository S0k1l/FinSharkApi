using FinSharkApi.Data;
using FinSharkApi.Interfaces;
using FinSharkApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinSharkApi.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }
        public Task<List<Stock>> GetAllAsync()
        {
            return _context.Stocks.ToListAsync();
        }
    }
}

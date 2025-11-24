using InventoryLedger.Domain.Entities;

namespace InventoryLedger.Domain.Interfaces;

public interface IStockTransactionRepository
{
    Task<IEnumerable<StockTransaction>> GetByItemIdAsync(int itemId);
    Task AddAsync(StockTransaction transaction);
    Task<int> GetCurrentQuantityAsync(int itemId);
}

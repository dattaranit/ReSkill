using Api.Models;

namespace Api.Repositories;

public interface IInventoryRepository
{
    Task<List<InventoryRecord>> GetAllAsync();
    Task<InventoryRecord?> GetByProductIdAsync(int productId);
    Task<bool> SetAvailableStockAsync(int productId, int availableStock);
}

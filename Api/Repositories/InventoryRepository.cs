using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;

public class InventoryRepository(StoreDbContext db) : IInventoryRepository
{
    public Task<List<InventoryRecord>> GetAllAsync() => db.Products
        .AsNoTracking()
        .OrderBy(product => product.ProductId)
        .Select(product => new InventoryRecord(product.ProductId, product.Name, product.Stock))
        .ToListAsync();

    public Task<InventoryRecord?> GetByProductIdAsync(int productId) => db.Products
        .AsNoTracking()
        .Where(product => product.ProductId == productId)
        .Select(product => new InventoryRecord(product.ProductId, product.Name, product.Stock))
        .FirstOrDefaultAsync();

    public async Task<bool> SetAvailableStockAsync(int productId, int availableStock)
    {
        if (availableStock < 0)
            throw new ArgumentOutOfRangeException(nameof(availableStock), "Available stock cannot be negative.");

        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product is null) return false;

        product.Stock = availableStock;
        await db.SaveChangesAsync();
        return true;
    }
}

using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;

public class ProductRepository(StoreDbContext db) : IProductRepository
{
    public async Task<(List<Product> Items, int TotalCount)> GetAllAsync(
        int? categoryId, int page, int pageSize, string sortBy, bool descending)
    {
        var filteredProducts = db.Products.AsNoTracking();
        if (categoryId.HasValue)
            filteredProducts = filteredProducts.Where(p => p.CategoryId == categoryId.Value);

        var totalCount = await filteredProducts.CountAsync();
        var orderColumn = sortBy.ToLowerInvariant() switch
        {
            "name" => "Name",
            "price" => "CAST(Price AS NUMERIC)",
            "stock" => "Stock",
            "categoryid" => "CategoryId",
            _ => "ProductId"
        };
        var direction = descending ? "DESC" : "ASC";
        var offset = (long)(page - 1) * pageSize;
        var sql = categoryId.HasValue
            ? $"SELECT * FROM Products WHERE CategoryId = {{0}} ORDER BY {orderColumn} {direction}, ProductId ASC LIMIT {{1}} OFFSET {{2}}"
            : $"SELECT * FROM Products ORDER BY {orderColumn} {direction}, ProductId ASC LIMIT {{0}} OFFSET {{1}}";

        var pageQuery = categoryId.HasValue
            ? db.Products.FromSqlRaw(sql, categoryId.Value, pageSize, offset)
            : db.Products.FromSqlRaw(sql, pageSize, offset);
        var items = await pageQuery.AsNoTracking().ToListAsync();
        return (items, totalCount);
    }

    public Task<Product?> GetByIdAsync(int id) => db.Products
        .AsNoTracking()
        .FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<Product> AddAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        if (!await db.Products.AnyAsync(p => p.ProductId == product.ProductId)) return false;
        db.Products.Update(product);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return false;
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return true;
    }
}

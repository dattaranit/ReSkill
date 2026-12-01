using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;

public class CategoryRepository(StoreDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync() => db.Categories
        .Include(category => category.Products)
        .AsNoTracking()
        .OrderBy(category => category.CategoryId)
        .ToListAsync();

    public Task<Category?> GetByIdAsync(int id) => db.Categories
        .Include(category => category.Products)
        .AsNoTracking()
        .FirstOrDefaultAsync(category => category.CategoryId == id);

    public async Task<Category> AddAsync(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        if (!await db.Categories.AnyAsync(c => c.CategoryId == category.CategoryId)) return false;
        db.Categories.Update(category);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return false;
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return true;
    }
}

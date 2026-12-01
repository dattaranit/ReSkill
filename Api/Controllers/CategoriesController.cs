using Api.Models;
using Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("categories")]
public class CategoryController(ICategoryRepository categories, IOutputCacheStore outputCache) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Category>>> GetAll() => await categories.GetAllAsync();

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Category>> GetById(int id)
    {
        var category = await categories.GetByIdAsync(id);
        return category is null ? NotFound() : category;
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create(Category category)
    {
        category.CategoryId = 0;
        var created = await categories.AddAsync(category);
        return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category category)
    {
        if (id != category.CategoryId) return BadRequest("Route id must match category id.");
        return await categories.UpdateAsync(category) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await categories.DeleteAsync(id)) return NotFound();
        await outputCache.EvictByTagAsync("product-data", HttpContext.RequestAborted);
        return NoContent();
    }
}

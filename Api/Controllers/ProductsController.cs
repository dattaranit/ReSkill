using Api.Models;
using Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Api.Controllers;

[ApiController]
[Route("products")]
public class ProductController(IProductRepository products, IOutputCacheStore outputCache) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [OutputCache(PolicyName = "PublicProductReads")]
    public async Task<ActionResult<PagedResult<Product>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string sortBy = "productId",
        [FromQuery] string sortOrder = "asc")
    {
        if (page < 1) return BadRequest("Page must be 1 or greater.");
        if (pageSize is < 1 or > 100) return BadRequest("Page size must be between 1 and 100.");

        var allowedSortFields = new[] { "productId", "name", "price", "stock", "categoryId" };
        sortBy = sortBy.Trim();
        if (!allowedSortFields.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            return BadRequest($"sortBy must be one of: {string.Join(", ", allowedSortFields)}.");
        var descending = sortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase);
        if (!descending && !sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase))
            return BadRequest("sortOrder must be 'asc' or 'desc'.");

        var result = await products.GetAllAsync(
            categoryId, page, pageSize, sortBy, descending);
        return Ok(new PagedResult<Product>(
            result.Items,
            page,
            pageSize,
            result.TotalCount,
            (int)Math.Ceiling(result.TotalCount / (double)pageSize)));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [OutputCache(PolicyName = "PublicProductReads")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await products.GetByIdAsync(id);
        return product is null ? NotFound() : product;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        product.ProductId = 0;
        var created = await products.AddAsync(product);
        await outputCache.EvictByTagAsync("product-data", HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.ProductId) return BadRequest("Route id must match product id.");
        if (!await products.UpdateAsync(product)) return NotFound();
        await outputCache.EvictByTagAsync("product-data", HttpContext.RequestAborted);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await products.DeleteAsync(id)) return NotFound();
        await outputCache.EvictByTagAsync("product-data", HttpContext.RequestAborted);
        return NoContent();
    }
}

using Api.Models;
using Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Api.Controllers;

[ApiController]
[Route("inventory")]
public class InventoryController(IInventoryRepository inventory, IOutputCacheStore outputCache) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [OutputCache(PolicyName = "PublicProductReads")]
    public async Task<ActionResult<List<InventoryRecord>>> GetAll() => await inventory.GetAllAsync();

    [HttpGet("{productId:int}")]
    [AllowAnonymous]
    [OutputCache(PolicyName = "PublicProductReads")]
    public async Task<ActionResult<InventoryRecord>> GetByProductId(int productId)
    {
        var record = await inventory.GetByProductIdAsync(productId);
        return record is null ? NotFound() : record;
    }

    [HttpPut("{productId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetAvailableStock(int productId, SetStockRequest request)
    {
        var updated = await inventory.SetAvailableStockAsync(productId, request.AvailableStock);
        if (!updated) return NotFound();
        await outputCache.EvictByTagAsync("product-data", HttpContext.RequestAborted);
        return NoContent();
    }
}

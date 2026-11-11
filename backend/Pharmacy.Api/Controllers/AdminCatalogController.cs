using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Admin.Catalog;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminCatalogController(IAdminCatalogService catalog) : ControllerBase
{
    [HttpGet("products/{id:int}")]
    public async Task<ActionResult<AdminProductDto>> GetProduct(int id, CancellationToken ct) =>
        Ok(await catalog.GetProductAsync(id, ct));

    [HttpPost("products")]
    public async Task<ActionResult<AdminProductDto>> CreateProduct(SaveProductRequest request, CancellationToken ct)
    {
        var product = await catalog.CreateProductAsync(request.ToCommand(), ct);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut("products/{id:int}")]
    public async Task<ActionResult<AdminProductDto>> UpdateProduct(int id, SaveProductRequest request, CancellationToken ct) =>
        Ok(await catalog.UpdateProductAsync(id, request.ToCommand(), ct));

    [HttpDelete("products/{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken ct)
    {
        await catalog.DeleteProductAsync(id, ct);
        return NoContent();
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<AdminCategoryDto>>> Categories(CancellationToken ct) =>
        Ok(await catalog.GetCategoriesAsync(ct));

    [HttpPost("categories")]
    public async Task<ActionResult<AdminCategoryDto>> CreateCategory(SaveCategoryRequest request, CancellationToken ct) =>
        Ok(await catalog.CreateCategoryAsync(request.ToCommand(), ct));

    [HttpPut("categories/{id:int}")]
    public async Task<ActionResult<AdminCategoryDto>> UpdateCategory(int id, SaveCategoryRequest request, CancellationToken ct) =>
        Ok(await catalog.UpdateCategoryAsync(id, request.ToCommand(), ct));

    [HttpDelete("categories/{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
    {
        await catalog.DeleteCategoryAsync(id, ct);
        return NoContent();
    }

    [HttpPost("manufacturers")]
    public async Task<ActionResult<int>> CreateManufacturer(SaveManufacturerRequest request, CancellationToken ct) =>
        Ok(await catalog.CreateManufacturerAsync(request.ToCommand(), ct));

    [HttpPut("manufacturers/{id:int}")]
    public async Task<IActionResult> UpdateManufacturer(int id, SaveManufacturerRequest request, CancellationToken ct)
    {
        await catalog.UpdateManufacturerAsync(id, request.ToCommand(), ct);
        return NoContent();
    }

    [HttpDelete("manufacturers/{id:int}")]
    public async Task<IActionResult> DeleteManufacturer(int id, CancellationToken ct)
    {
        await catalog.DeleteManufacturerAsync(id, ct);
        return NoContent();
    }
}

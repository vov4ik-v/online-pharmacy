using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(ICatalogService catalog, IPharmacyService pharmacies) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> Search([FromQuery] ProductSearchRequest request, CancellationToken ct) =>
        Ok(await catalog.SearchProductsAsync(request.ToQuery(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailsDto>> Get(int id, CancellationToken ct)
    {
        var product = await catalog.GetProductAsync(id, ct);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("{id:int}/availability")]
    public async Task<ActionResult<IReadOnlyList<PharmacyAvailabilityDto>>> Availability(int id, [FromQuery] LocationRequest location, CancellationToken ct)
    {
        if (await catalog.GetProductAsync(id, ct) is null) return NotFound();
        return Ok(await pharmacies.GetProductAvailabilityAsync(id, location.ToGeoPoint(), ct));
    }
}

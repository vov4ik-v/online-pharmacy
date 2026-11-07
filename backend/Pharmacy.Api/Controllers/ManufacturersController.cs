using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Catalog;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/manufacturers")]
public class ManufacturersController(ICatalogService catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerListItemDto>>> GetAll(CancellationToken ct) =>
        Ok(await catalog.GetManufacturersAsync(ct));
}

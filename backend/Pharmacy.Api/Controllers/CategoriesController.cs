using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Catalog;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICatalogService catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryNodeDto>>> GetTree(CancellationToken ct) =>
        Ok(await catalog.GetCategoryTreeAsync(ct));
}

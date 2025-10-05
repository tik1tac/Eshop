using CatalogService.Core.DTOs;
using CatalogService.Core.Interfaces;
using CatalogService.Core.Model;

using Mapster;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.API.Controllers;

[ApiController]
[Route("categories")]
[Authorize]
public class CategoriesController : Controller
{
    private readonly IServiceManager service;
    public CategoriesController(IServiceManager _service)
    {
        service = _service;
    }

    [HttpGet("{id}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetCategoryByIdAsync(string id)
    {
        var category = await service.CategoriesService.GetByIdAsync(id);

        if (category is null)
            return NotFound("Category Not Found");

        return Ok(category);
    }

    [HttpPost("create")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategoryAsync([FromBody] CategoryDTO prod)
    {
        var category = prod.Adapt<Categories>();
        await service.CategoriesService.CreateAsync(category);

        return Ok("Category Create");
    }
    [HttpPost("del/{id}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveCategoryAsync(string id)
    {
        var category = await service.CategoriesService.GetByIdAsync(id);
        if (category is null)
            return NotFound();

        await service.CategoriesService.RemoveAsync(id);

        return Ok("Category Del");
    }
}

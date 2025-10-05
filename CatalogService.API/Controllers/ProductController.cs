using CatalogService.Core.DTOs;
using CatalogService.Core.Interfaces;
using CatalogService.Core.Model;

using Mapster;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.API.Controllers
{
    [ApiController]
    [Route("product")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IServiceManager service;
        public ProductController(IServiceManager _service)
        {
            service = _service;
        }

        [HttpGet]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            var products = await service.ProductService.GetAllAsync();

            if (!products.Any())
                return NotFound("Products Not Found");

            return Ok(products);
        }
        [HttpGet("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetProductByIdAsync(string id)
        {
            var product = await service.ProductService.GetByIdAsync(id);

            if (product is null)
                return NotFound("Product Not Found");

            return Ok(product);
        }
        [HttpPost("create")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProductAsync([FromBody] ProductDTO prod)
        {
            var product = prod.Adapt<Products>();
            await service.ProductService.CreateAsync(product);

            return Ok("Product Create");
        }
        [HttpPost("update/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProductAsync([FromBody] ProductDTO prod, string id)
        {
            var product = await service.ProductService.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            product = prod.Adapt<Products>();
            await service.ProductService.UpdateAsync(id, product);

            return Ok("Product Update");
        }
        [HttpPost("del/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveProductAsync(string id)
        {
            var product = await service.ProductService.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            await service.ProductService.RemoveAsync(id);

            return Ok("Product Del");
        }
    }
}

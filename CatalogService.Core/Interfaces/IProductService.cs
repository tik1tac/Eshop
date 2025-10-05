using CatalogService.Core.Model;

namespace CatalogService.Core.Interfaces;

public interface IProductService
{
    Task CreateAsync(Products products);
    Task UpdateAsync(string Id,Products products);
    Task RemoveAsync(string Id);
    Task<Products> GetByIdAsync(string Id);
    Task<List<Products>> GetAllAsync();
}

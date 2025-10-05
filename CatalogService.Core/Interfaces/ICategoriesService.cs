using CatalogService.Core.Model;

namespace CatalogService.Core.Interfaces;

public interface ICategoriesService
{
    Task CreateAsync(Categories categories);
    Task RemoveAsync(string Id);
    Task<Categories> GetByIdAsync(string Id);
}

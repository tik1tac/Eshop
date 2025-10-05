namespace CatalogService.Core.Interfaces;

public interface IServiceManager
{
    IProductService ProductService { get; }
    ICategoriesService CategoriesService { get; }
}

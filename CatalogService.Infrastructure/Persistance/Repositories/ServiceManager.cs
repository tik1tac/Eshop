using CatalogService.Core.Interfaces;

namespace CatalogService.Infrastructure.Persistance.Repositories;

public class ServiceManager : IServiceManager
{
    private readonly IProductService _productService;
    private readonly ICategoriesService _categoriesService;
    public ServiceManager(IProductService prod, ICategoriesService cat) => (_productService, _categoriesService) = (prod, cat);
    public IProductService ProductService => _productService;

    public ICategoriesService CategoriesService => _categoriesService;
}

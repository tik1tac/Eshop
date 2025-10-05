namespace CatalogService.Infrastructure.Persistance;

public class CatalogDatabaseSettings
{
    public string CategoriesCollectionName { get; set; } = null!;

    public string ProductsCollectionName { get; set; } = null!;
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;
}

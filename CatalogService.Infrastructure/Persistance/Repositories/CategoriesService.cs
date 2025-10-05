
using CatalogService.Core.Interfaces;
using CatalogService.Core.Model;

using Microsoft.Extensions.Options;

using MongoDB.Bson;
using MongoDB.Driver;

namespace CatalogService.Infrastructure.Persistance.Repositories;

public class CategoriesService : ICategoriesService
{
    private readonly IMongoCollection<Categories> _categoriesCollection;
    public CategoriesService(IOptions<CatalogDatabaseSettings> categoriesDatabaseSettings, IMongoClient client)
    {
        var database = client.GetDatabase(categoriesDatabaseSettings.Value.DatabaseName);
        _categoriesCollection = database.GetCollection<Categories>(categoriesDatabaseSettings.Value.CategoriesCollectionName);
    }
    public async Task CreateAsync(Categories categories)
    {
        categories.Id = ObjectId.GenerateNewId().ToString();
        await _categoriesCollection.InsertOneAsync(categories);
    }

    public async Task<Categories> GetByIdAsync(string Id) => await _categoriesCollection.Find(p => p.Id == Id).FirstOrDefaultAsync();

    public async Task RemoveAsync(string Id) => await _categoriesCollection.DeleteOneAsync(p => p.Id == Id);

}

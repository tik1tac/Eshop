
using CatalogService.Core.Interfaces;
using CatalogService.Core.Model;

using Microsoft.Extensions.Options;

using MongoDB.Bson;
using MongoDB.Driver;

namespace CatalogService.Infrastructure.Persistance.Repositories;

public class ProductsService : IProductService
{
    private readonly IMongoCollection<Products> _productsCollection;
    public ProductsService(IOptions<CatalogDatabaseSettings> catalogDatabaseSettings, IMongoClient client)
    {
        var database = client.GetDatabase(catalogDatabaseSettings.Value.DatabaseName);
        _productsCollection = database.GetCollection<Products>(catalogDatabaseSettings.Value.ProductsCollectionName);
    }
    public async Task CreateAsync(Products products)
    {
        products.Id=ObjectId.GenerateNewId().ToString();
        await _productsCollection.InsertOneAsync(products);
    }

    public async Task<List<Products>> GetAllAsync() => await _productsCollection.Find(p => true).ToListAsync();

    public async Task<Products> GetByIdAsync(string Id)=>await _productsCollection.Find(p => p.Id==Id).FirstOrDefaultAsync();

    public async Task RemoveAsync(string Id) => await _productsCollection.DeleteOneAsync(p => p.Id == Id);

    public async Task UpdateAsync(string Id, Products products) => await _productsCollection.ReplaceOneAsync(p => p.Id == Id, products);
}

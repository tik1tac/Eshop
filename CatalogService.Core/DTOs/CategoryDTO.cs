using CatalogService.Core.Model;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Core.DTOs;

public class CategoryDTO
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<string>? Products { get; set; } = null!;
    public List<Products>? ProductList { get; set; } = null!;
}

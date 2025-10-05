using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Core.Model;

public class Categories
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [BsonRepresentation(BsonType.ObjectId)]
    public List<string>? Products { get; set; } = null!;
    [BsonIgnore]
    public List<Products>? ProductList { get; set; } = null!;
}

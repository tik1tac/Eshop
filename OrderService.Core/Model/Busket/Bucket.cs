

namespace OrderService.Core.Model.Busket;

public class Bucket
{
    public Guid UserId { get; set; }
    public List<BucketItem> Items { get; set; } = new List<BucketItem>();
    public decimal TotalAmount { get; set; }
}

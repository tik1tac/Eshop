namespace BucketService.Core.Model;

public class Busket
{
    public string UserId { get; set; }
    public List<BusketItem> Items { get; set; } = new List<BusketItem>();
    public decimal TotalAmount { get; set; }
}

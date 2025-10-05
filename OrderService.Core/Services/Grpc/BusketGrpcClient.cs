using System.Collections.Generic;

using BusketOrder.Grpc;

using OrderService.Core.Model.Busket;

namespace OrderService.Core.Services.Grpc;

public class BusketGrpcClient
{
    private readonly BusketServices.BusketServicesClient client;
    public BusketGrpcClient(BusketServices.BusketServicesClient _client)
    {
        client = _client;
    }
    public async Task<Bucket> GetBusket(Guid userId)
    {
        try
        {
            var response = await client.GetBusketByIdAsync(new GetBusketRequest { UserId = userId.ToString() });
            var busketItem = new List<BucketItem>();
            var item=new BucketItem();
            foreach (var elem in response.Items)
            {
                item= new BucketItem
                {
                    Quantity = Convert.ToInt32(elem.Quantity),
                    Price = Convert.ToInt32(elem.Price)
                };
                busketItem.Add(item);
            }
            
            var busket = new Bucket
            {
                UserId = Guid.Parse(response.BusketId),
                Items = busketItem,
                TotalAmount = Convert.ToDecimal(response.TotalAmount)
            };

            return busket;
        }
        catch (Exception)
        {
            return null!;
        }
    }
}

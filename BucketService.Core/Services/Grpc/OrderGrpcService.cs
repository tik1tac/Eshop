using BucketService.Core.Interfaces;
using BucketService.Core.Model;

using BusketOrder.Grpc;

using Grpc.Core;


namespace BucketService.Core.Services.Grpc;

public class OrderGrpcService : BusketServices.BusketServicesBase
{
    private readonly ICasheService service;
    public OrderGrpcService(ICasheService _service)
    {
        service = _service;
    }
    public override async Task<BusketResponse> GetBusketById(GetBusketRequest request, ServerCallContext context)
    {
        var busket = await service.GetCashBusket(request.BusketId);
        var response = new BusketResponse();
        response.BusketId = busket.UserId.ToString();
        response.TotalAmount = busket.TotalAmount.ToString();
        response.Items.AddRange(busket.Items.Select(x => new BusketOrder.Grpc.BusketItem
        {
            Price = x.Price.ToString(),
            Quantity = x.Quantity.ToString()
        }));
        return response;
    }

}

using Auth.Core.Interfaces.User;

using AuthOrder.Grpc;

using Grpc.Core;

namespace Auth.Core.Services.Grpc;

public class OrderGrpcService : AuthOrderService.AuthOrderServiceBase
{
    private readonly IAddressRepository address;
    public OrderGrpcService(IAddressRepository _address)
    {
        address = _address;
    }

    public override async Task<GetUserAddressResponse> GetUserAddress(GetUserAddressRequest request, ServerCallContext context)
    {
        var res = await address.GetAddressByUserIdAsync(Guid.Parse(request.UserId));
        var response = new GetUserAddressResponse();
        if (res is not null)
        {
            response.Address.Id = res.Id.ToString();
            response.UserId = res.UserId.ToString();
            response.Address.City = res.City;
            response.Address.State = res.State;
            response.Address.PostalCode = res.PostalCode;
            response.Address.Country = res.Country;
        }

        return response;
    }
}

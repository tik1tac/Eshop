using AuthOrder.Grpc;

using OrderService.Core.Model.Auth;

namespace OrderService.Core.Services.Grpc;

public class AuthGrpcClient
{
    private readonly AuthOrderService.AuthOrderServiceClient client;
    public AuthGrpcClient(AuthOrderService.AuthOrderServiceClient _client)
    {
        client = _client;
    }
    public async Task<SgippingAddress> GetAddress(Guid userId)
    {
        try
        {
            var response = await client.GetUserAddressAsync(new GetUserAddressRequest { UserId=userId.ToString() });
            var address=new SgippingAddress
            {
                Id=Guid.Parse(response.Address.Id),
                UserId = Guid.Parse(response.UserId),
                City = response.Address.City,
                State = response.Address.State,
                PostalCode = response.Address.PostalCode,
                Country = response.Address.Country
            };
            return address;
        }
        catch (Exception)
        {
            return null!;
        }
    }
}

using Auth.Core.DTOs.Address;
using Auth.Core.Model;

namespace Auth.Core.Interfaces.User;

public interface IAddressRepository:IRepository<ShippingAddress>
{
    Task AddAddressASync(CreateUpdateAddress address);
    Task<List<ShippingAddress>> GetAddressAsync();
    Task UpdateAdressAsync(ShippingAddress address);
    Task DeleteAddressAsync(ShippingAddress address);
    Task<ShippingAddress> GetAddressByUserIdAsync(Guid id);
}

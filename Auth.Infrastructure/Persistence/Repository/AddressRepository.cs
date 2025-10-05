

using Auth.Core.DTOs.Address;
using Auth.Core.Interfaces.User;
using Auth.Core.Model;

using Mapster;

namespace Auth.Infrastructure.Persistence.Repository
{
    public class AddressRepository : RepositoryBase<ShippingAddress>, IAddressRepository
    {
        public AddressRepository(AuthContext context) : base(context)
        {
        }

        public async Task AddAddressASync(CreateUpdateAddress address) => await AddAsync(address.Adapt<ShippingAddress>());

        public async Task DeleteAddressAsync(ShippingAddress address)=> await DeleteAsync(address);

        public async Task<List<ShippingAddress>> GetAddressAsync()=>await GetAllAsync();

        public async Task<ShippingAddress> GetAddressByUserIdAsync(Guid id)=> (await GetByConditionAsync(p => p.Id.Equals(id))).FirstOrDefault();

        public async Task UpdateAdressAsync(ShippingAddress address)=>await UpdateAsync(address);
    }
}

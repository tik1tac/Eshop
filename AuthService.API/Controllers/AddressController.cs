using Auth.Core.DTOs.Address;
using Auth.Core.Interfaces.User;

using Mapster;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers
{
    [ApiController]
    [Route("address")]
    [Authorize]
    public class AddressController : Controller
    {
        private readonly IAddressRepository addrServ;
        public AddressController(IAddressRepository _address)
        {
            addrServ = _address;
        }
        [HttpGet]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetAllAdress()
        {
            var adresses = await addrServ.GetAllAsync();
            if (!adresses.Any())
                return NotFound("Adresses Not Found");

            return Ok(adresses);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAddress([FromBody] CreateUpdateAddress address)
        {
            await addrServ.AddAddressASync(address);
            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAdress(Guid id, [FromBody] CreateUpdateAddress addr)
        {
            var adresses = await addrServ.GetAddressByUserIdAsync(id);
            if (adresses is null)
                return NotFound("Adresse Not Found");

            addrServ.Adapt(addr);
            await addrServ.UpdateAdressAsync(adresses);

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAdress(Guid id)
        {
            var adresses = await addrServ.GetAddressByUserIdAsync(id);
            if (adresses is null)
                return NotFound("Adresse Not Found");

            await addrServ.DeleteAddressAsync(adresses);

            return Ok();
        }
    }
}

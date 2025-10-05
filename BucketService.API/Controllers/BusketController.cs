using BucketService.Core.Interfaces;
using BucketService.Core.Model;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BucketService.API.Controllers
{
    [ApiController]
    [Route("busket")]
    [Authorize]
    public class BusketController : Controller
    {
        private readonly ICasheService service;
        private bool IsCashe { get; set; } = false;
        public BusketController(ICasheService _service)
        {
            service = _service;
        }

        [HttpPost()]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBusket([FromBody] BusketItem busketitem)
        {
            var instanceId = GetInstanceId();
            var cacheKey = $"Busket_Cache_{instanceId}";
            var listBusket = new List<BusketItem>() { busketitem };
            var busket = new Busket
            {
                UserId=instanceId,
                Items = listBusket,
                TotalAmount=busketitem.Quantity * busketitem.Price
            };

            await service.SetCasheData(cacheKey, busket, TimeSpan.FromSeconds(60));

            return Ok();
        }
        [HttpPut("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBusket([FromBody] BusketItem busketItem,string id)
        {
            var busket = await service.GetCashBusket(id);

            if(busket.Items.Contains(busketItem))
            {
                var prod = busket.Items.Where(p => p.ProductId.Equals(busketItem.ProductId)).First();
                prod.Quantity++;
                busket.TotalAmount += prod.Price * prod.Quantity;
            }
            else
            {
                busket.Items.Add(busketItem);
                busket.TotalAmount += busketItem.Quantity * busketItem.Price;
            }

            await service.SetCasheData(id, busket, TimeSpan.FromSeconds(60));

            return Ok();
        }
        [HttpGet("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetBusket(string id)
        {
            var busket= await service.GetCashBusket(id);
            if (busket is null)
                return NotFound();

            return Ok(busket);
        }
        [HttpDelete("{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBusket(string id)
        {
            await service.RemoveCasheData(id);
            return Ok();
        }

        private string GetInstanceId()
        {
            var instanceId = HttpContext.Session.GetString("InstanceId");
            if (string.IsNullOrEmpty(instanceId))
            {
                instanceId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("InstanceId", instanceId);
            }
            return instanceId;
        }
    }
}

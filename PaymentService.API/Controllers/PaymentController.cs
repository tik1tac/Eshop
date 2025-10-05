using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PaymentService.Core.Interfaces;
using PaymentService.Core.Model;

namespace PaymentService.API.Controllers
{
    [ApiController]
    [Route("payment")]
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IPaymentService payment;
        public PaymentController(IPaymentService _service)
        {
            payment = _service;
        }
        //[Authorize]
        //[ValidateAntiForgeryToken]
        //[HttpPost]
        //public async Task<IActionResult> CreatePay([FromBody] Payment pay)
        //{
        //    await payment.AddPayAsync(pay);
        //    return Ok();
        //}
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet("userPays/{id}")]
        public async Task<IActionResult> GetPayForUser(Guid id)
        {
            var pays = await payment.GetUserPaymentsAsync(id);
            if (pays is null) return NotFound("Pays Not Found");

            return Ok(pays);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPay(Guid id)
        {
            var pays = await payment.GetPaymentAsync(id);
            if (pays is null) return NotFound("Pays Not Found");

            return Ok(pays);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePay(Guid id)
        {
            var pays = await payment.GetPaymentAsync(id);
            if (pays is null) return NotFound("Pays Not Found");

            await payment.DeletePayAsync(pays);
            return Ok();
        }
    }
}

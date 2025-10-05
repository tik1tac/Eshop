using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using NotificationService.Core.Interfaces;
using NotificationService.Core.Model;

namespace NotificationService.API.Controllers
{
    [ApiController]
    [Route("notif")]
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService notification;
        private readonly INotificationTemplate template;
        public NotificationController(INotificationService _service, INotificationTemplate _template)
        {
            notification = _service;
            template = _template;
        }

        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet("id")]
        public async Task<IActionResult> GetNotificationMessage(Guid id)
        {
            var model = await notification.GetNotification(id);
            if (model == null) return NotFound();


            return Ok(model);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet]
        public async Task<IActionResult> GetAllNotificationMessage()
        {
            var model = await notification.GetAllNotification();
            if (model == null) return NotFound();

            return Ok(model);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> CreateNotificationMessage([FromBody] NotificationMessage message)
        {
            await notification.CreateNotification(message);
            return Ok();
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpDelete("id")]
        public async Task<IActionResult> DeleteNotificationMessage(Guid id)
        {
            var model = await notification.GetNotification(id);
            if (model == null) return NotFound();

            await notification.DeleteNotification(model);
            return Ok();
        }



        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet("id")]
        public async Task<IActionResult> GetNotificationTemplate(Guid id)
        {
            var model = await template.GetNotificationTempl(id);
            if (model == null) return NotFound();

            return Ok();
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet]
        public async Task<IActionResult> GetAllNotificationTemplate()
        {
            var model = await template.GetAllNotificationTempl();
            if (model == null) return NotFound();

            return Ok();
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> CreateNotificationTemplate([FromBody] NotificationTemplate templ)
        {
            await template.CreateNotificationTempl(templ);
            return Ok();
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpDelete("id")]
        public async Task<IActionResult> DeleteNotificationTemplate(Guid id)
        {
            var model = await template.GetNotificationTempl(id);
            if (model == null) return NotFound();

            await template.DeleteNotificationTempl(model);
            return Ok();
        }
    }
}

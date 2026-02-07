using Microsoft.AspNetCore.Mvc;
using NotificationEngine.UI.Models;
using NotificationEngine.ViewModels;
using System.Text;
using System.Text.Json;

namespace NotificationEngine.UI.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public NotificationsController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(NotificationDto model)
        {
            var client = _clientFactory.CreateClient("NotificationAPI");

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync("/Notifications", content);

            return RedirectToAction("Create");
        }
    }
}

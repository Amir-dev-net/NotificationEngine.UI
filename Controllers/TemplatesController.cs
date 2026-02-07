using Microsoft.AspNetCore.Mvc;
using NotificationEngine.UI.Models;
using NotificationEngine.UI.Services;
using NotificationEngine.ViewModels;
using System.Text.Json;

namespace NotificationEngine.UI.Controllers
{
    public class TemplatesController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public TemplatesController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("NotificationAPI");
            var response = await client.GetAsync("/Templates");

            var json = await response.Content.ReadAsStringAsync();
            var templates = JsonSerializer.Deserialize<List<NotificationTemplateDto>>(
                json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(templates);
        }
    }
}

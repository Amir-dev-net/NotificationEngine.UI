using Microsoft.AspNetCore.Mvc;
using NotificationEngine.ViewModels;

namespace NotificationEngine.UI.Services
{
    public class NotificationApiService
    {
        private readonly HttpClient _client;

        public NotificationApiService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("NotificationAPI");
        }

        public async Task<List<NotificationDto>> GetTemplates()
        {
            return await _client.GetFromJsonAsync<List<NotificationDto>>("Templates");
        }

        public async Task CreateTemplate(NotificationDto model)
        {
            await _client.PostAsJsonAsync("Templates", model);
        }

        // === Send Notification ===
        public async Task<int> SendNotification(NotificationTemplateDto model)
        {
            var response = await _client.PostAsJsonAsync("Notifications", model);
            return await response.Content.ReadFromJsonAsync<int>();
        }
    }
}

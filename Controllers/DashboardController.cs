using Microsoft.AspNetCore.Mvc;
using NotificationEngine.ViewModels;
using System.Text;
using System.Text.Json;

namespace NotificationEngine.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public DashboardController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("NotificationAPI");

            // ---- Get Notifications ----
            var notificationsResponse = await client.GetAsync("/Notifications");
            notificationsResponse.EnsureSuccessStatusCode();

            var notificationsJson = await notificationsResponse.Content.ReadAsStringAsync();
            var notifications = JsonSerializer.Deserialize<List<NotificationDto>>(
                notificationsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationDto>();


            // ---- Get Templates ----
            var templatesResponse = await client.GetAsync("/Templates");
            templatesResponse.EnsureSuccessStatusCode();

            var templatesJson = await templatesResponse.Content.ReadAsStringAsync();
            var templates = JsonSerializer.Deserialize<List<NotificationTemplateDto>>(
                templatesJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationTemplateDto>();


            // ---- Build Dashboard ViewModel ----
            var viewModel = new DashboardViewModel
            {
                TotalNotifications = notifications.Count,
                SentNotifications = notifications.Count(n => n.Status == "Sent"),
                PendingNotifications = notifications.Count(n => n.Status == "Pending"),
                FailedNotifications = notifications.Count(n => n.Status == "Failed"),
                RecentNotifications = notifications
                                        .OrderByDescending(n => n.CreatedAt)
                                        .Take(5)
                                        .ToList(),
                TotalTemplates = templates.Count
            };

            viewModel.SuccessRate = viewModel.TotalNotifications > 0
                ? Math.Round(
                    (double)viewModel.SentNotifications / viewModel.TotalNotifications * 100, 1)
                : 0;

            return View(viewModel);
        }


        public async Task<IActionResult> Notifications(string search = "", string channel = "all")
        {
            var client = _clientFactory.CreateClient("NotificationAPI");

            // ---- Get Notifications ----
            var notificationsResponse = await client.GetAsync("/Notifications");
            notificationsResponse.EnsureSuccessStatusCode();

            var notificationsJson = await notificationsResponse.Content.ReadAsStringAsync();
            var notifications = JsonSerializer.Deserialize<List<NotificationDto>>(
                notificationsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationDto>();


            // ---- Get Templates ----
            var templatesResponse = await client.GetAsync("/Templates");
            templatesResponse.EnsureSuccessStatusCode();

            var templatesJson = await templatesResponse.Content.ReadAsStringAsync();
            var templates = JsonSerializer.Deserialize<List<NotificationTemplateDto>>(
                templatesJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationTemplateDto>();

            if (!string.IsNullOrEmpty(search))
            {
                notifications = notifications.Where(n => 
                    n.Recipient.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (channel != "all")
            {
                notifications = notifications.Where(n => 
                    n.Channel.Equals(channel, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var viewModel = new NotificationsViewModel
            {
                Notifications = notifications.OrderByDescending(n => n.CreatedAt).ToList(),
                Templates = templates.ToList(),
                SearchTerm = search,
                SelectedChannel = channel,
                Channels = notifications.Select(n => n.Channel).Distinct().ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(CreateNotificationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid notification data";
                return RedirectToAction("Notifications");
            }

            try
            {
                var notification = new NotificationDto
                {
                    template_id = model.TemplateId,
                    Recipient = model.Recipient,
                    Data = model.Data,
                    Channel = model.Channel,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    RetryCount = 0
                };

                var client = _clientFactory.CreateClient("NotificationAPI");

                var json = JsonSerializer.Serialize(notification);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await client.PostAsync("/Notifications", content);

                TempData["Success"] = "Notification created successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating notification: {ex.Message}";
            }

            return RedirectToAction("Notifications");
        }

        public async Task<IActionResult> Templates()
        {
            var client = _clientFactory.CreateClient("NotificationAPI");

            // ---- Get Templates ----
            var templatesResponse = await client.GetAsync("/Templates");
            templatesResponse.EnsureSuccessStatusCode();

            var templatesJson = await templatesResponse.Content.ReadAsStringAsync();
            var templates = JsonSerializer.Deserialize<List<NotificationTemplateDto>>(
                templatesJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationTemplateDto>();

            return View(templates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemplate(CreateTemplateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid template data";
                return RedirectToAction("Templates");
            }

            try
            {
                var template = new NotificationTemplateDto
                {
                    Name = model.Name,
                    Channel = model.Channel,
                    Content = model.Content,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var client = _clientFactory.CreateClient("NotificationAPI");

                var json = JsonSerializer.Serialize(template);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await client.PostAsync("/Templates", content);

                TempData["Success"] = "Template created successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating template: {ex.Message}";
            }

            return RedirectToAction("Templates");
        }

        public async Task<IActionResult> Analytics()
        {
            var client = _clientFactory.CreateClient("NotificationAPI");

            // ---- Get Notifications ----
            var notificationsResponse = await client.GetAsync("/Notifications");
            notificationsResponse.EnsureSuccessStatusCode();

            var notificationsJson = await notificationsResponse.Content.ReadAsStringAsync();
            var notifications = JsonSerializer.Deserialize<List<NotificationDto>>(
                notificationsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<NotificationDto>();

            var channelStats = notifications
                .GroupBy(n => n.Channel)
                .Select(g => new ChannelStatistic
                {
                    Channel = g.Key,
                    Count = g.Count(),
                    Percentage = notifications.Any() ? Math.Round((double)g.Count() / notifications.Count() * 100, 1) : 0
                })
                .ToList();

            var statusStats = notifications
                .GroupBy(n => n.Status)
                .Select(g => new StatusStatistic
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Percentage = notifications.Any() ? Math.Round((double)g.Count() / notifications.Count() * 100, 1) : 0
                })
                .ToList();

            var viewModel = new AnalyticsViewModel
            {
                ChannelStatistics = channelStats,
                StatusStatistics = statusStats,
                TotalNotifications = notifications.Count(),
                SuccessRate = notifications.Any() 
                    ? Math.Round((double)notifications.Count(n => n.Status == "Sent") / notifications.Count() * 100, 1) 
                    : 0
            };

            return View(viewModel);
        }
    }
}

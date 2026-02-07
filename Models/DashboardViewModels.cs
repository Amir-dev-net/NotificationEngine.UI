using NotificationEngine.UI.Models;
using System.ComponentModel.DataAnnotations;

namespace NotificationEngine.ViewModels
{
    public class NotificationDto
    {
        public int template_id { get; set; }
        public string Recipient { get; set; } = null!;
        public object Data { get; set; } = null!;  // <-- change here
        public string Channel { get; set; } = null!;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public int RetryCount { get; set; } = 0;
        public string? ErrorMessage { get; set; }
        public int? notification_id { get; set; }
    }

    public class NotificationTemplateDto
    {
        public int TemplateId { get; set; }
        public string Name { get; set; }
        public string Channel { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    public class DashboardViewModel
    {
        public int TotalNotifications { get; set; }
        public int SentNotifications { get; set; }
        public int PendingNotifications { get; set; }
        public int FailedNotifications { get; set; }
        public double SuccessRate { get; set; }
        public int TotalTemplates { get; set; }
        public List<NotificationDto> RecentNotifications { get; set; } = new();
    }

    public class NotificationsViewModel
    {
        public List<NotificationDto> Notifications { get; set; } = new();
        public List<NotificationTemplateDto> Templates { get; set; } = new();
        public string SearchTerm { get; set; } = "";
        public string SelectedChannel { get; set; } = "all";
        public List<string> Channels { get; set; } = new();
    }

    public class CreateNotificationViewModel
    {
        [Required]
        public int TemplateId { get; set; }

        [Required]
        public string Recipient { get; set; } = string.Empty;

        [Required]
        public object Data { get; set; } = new { };

        [Required]
        public string Channel { get; set; } = "Email";
    }

    public class CreateTemplateViewModel
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Channel { get; set; } = "Email";

        [Required]
        public string Content { get; set; } = string.Empty;
    }

    public class AnalyticsViewModel
    {
        public List<ChannelStatistic> ChannelStatistics { get; set; } = new();
        public List<StatusStatistic> StatusStatistics { get; set; } = new();
        public int TotalNotifications { get; set; }
        public double SuccessRate { get; set; }
    }

    public class ChannelStatistic
    {
        public string Channel { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class StatusStatistic
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}

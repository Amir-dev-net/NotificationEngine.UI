namespace NotificationEngine.UI.Models
{
    public class NotificationDto
    {
        public int template_id { get; set; }
        public string Recipient { get; set; }
        public string Data { get; set; }
        public string Channel { get; set; }
    }
}

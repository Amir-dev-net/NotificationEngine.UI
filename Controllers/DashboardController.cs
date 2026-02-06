using Microsoft.AspNetCore.Mvc;
using NotificationEngine.UI.Services;

namespace NotificationEngine.UI.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

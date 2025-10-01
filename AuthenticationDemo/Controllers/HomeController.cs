using System.Diagnostics;
using AuthenticationDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                ViewBag.User = User.Identity.Name;
                return View();
            }

            // Eðer login yapýlmamýþsa Login sayfasýna gönder
            return RedirectToAction("Login", "Account");
        }
    }
}

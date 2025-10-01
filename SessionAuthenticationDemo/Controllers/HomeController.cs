using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SessionAuthenticationDemo.Models;

namespace SessionAuthenticationDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Username = username;
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using SolaRain.Models;
using System.Diagnostics;

namespace SolaRain.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // --- Yeni eklediğimiz kısım burası ---
        public IActionResult About()
        {
            return View();
        }
        // -------------------------------------

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Benefits()
        {
            return View();
        }
        public IActionResult Services()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace SolaRain.Controllers
{
    public partial class SearchController : Controller
    {
        public IActionResult Index(string query)
        {
            // İdris buraya arama algoritmasını yazacak.
            // Biz şimdilik kullanıcıya ne aradığını geri gösterelim.
            ViewBag.SearchQuery = query;
            return View();
        }
    }
}
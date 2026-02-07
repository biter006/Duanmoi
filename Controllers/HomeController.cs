using System.Diagnostics;
using Duanmoi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Duanmoi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [Route("tinh/{a}/{b}")]
        public string Tinh(int a, int b)
        {
            int tong = a + b;
            return $"Tong {a} và {b} là: {tong}";
        }
    }
}

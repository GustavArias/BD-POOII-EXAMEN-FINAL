using System.Diagnostics;
using EF_POOII_GUSTAVO_ARIAS.Models;
using Microsoft.AspNetCore.Mvc;

namespace EF_POOII_GUSTAVO_ARIAS.Controllers
{
    public class HomeController : Controller
    {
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
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using _2387701131_NguyenPhiPhuc_TH4.Models;

namespace _2387701131_NguyenPhiPhuc_TH4.Controllers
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

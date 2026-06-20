using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _2387701131_NguyenPhiPhuc_TH4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        // Trang Dashboard quản trị
        public IActionResult Index()
        {
            return View();
        }
    }
}

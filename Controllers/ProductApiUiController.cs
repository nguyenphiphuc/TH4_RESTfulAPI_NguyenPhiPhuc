using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using _2387701131_NguyenPhiPhuc_TH4.Repositories;

namespace _2387701131_NguyenPhiPhuc_TH4.Controllers
{
    public class ProductApiUiController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public ProductApiUiController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }
    }
}

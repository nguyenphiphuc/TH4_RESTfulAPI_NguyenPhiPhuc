using Microsoft.AspNetCore.Mvc;
using _2387701131_NguyenPhiPhuc_TH4.Models;
using _2387701131_NguyenPhiPhuc_TH4.Repositories;

namespace _2387701131_NguyenPhiPhuc_TH4.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Hiển thị danh sách sản phẩm công khai (cho khách hàng xem)
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        // Xem chi tiết sản phẩm kèm bộ sưu tập ảnh
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
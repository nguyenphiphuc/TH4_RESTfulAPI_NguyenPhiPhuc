using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using _2387701131_NguyenPhiPhuc_TH4.Models;
using _2387701131_NguyenPhiPhuc_TH4.Repositories;

namespace _2387701131_NguyenPhiPhuc_TH4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly ApplicationDbContext _context;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment environment,
            ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _environment = environment;
            _context = context;
        }

        // Hiển thị danh sách sản phẩm cho Admin
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        // Hiển thị form thêm sản phẩm
        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // Xử lý thêm sản phẩm mới vào DB
        [HttpPost]
        public async Task<IActionResult> Add(Product product, IFormFile? ImageFile, List<IFormFile>? DetailImages)
        {
            if (ModelState.IsValid)
            {
                // Lưu ảnh đại diện
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    product.ImageUrl = await SaveImageAsync(ImageFile);
                }

                // Lưu danh sách ảnh chi tiết
                if (DetailImages != null && DetailImages.Count > 0)
                {
                    product.ProductImages = new List<ProductImage>();
                    foreach (var file in DetailImages)
                    {
                        if (file.Length > 0)
                        {
                            var detailUrl = await SaveImageAsync(file);
                            product.ProductImages.Add(new ProductImage { ImageUrl = detailUrl });
                        }
                    }
                }

                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        // Hiển thị form chỉnh sửa sản phẩm
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // Xử lý cập nhật sản phẩm vào DB
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? ImageFile, List<IFormFile>? DetailImages)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Lấy entity đang được EF track từ DB
                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Cập nhật các thuộc tính trực tiếp trên entity đang track
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;

                // Xử lý ảnh đại diện mới
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Xóa ảnh cũ nếu có
                    if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                    {
                        DeleteImage(existingProduct.ImageUrl);
                    }
                    existingProduct.ImageUrl = await SaveImageAsync(ImageFile);
                }

                // Xử lý ảnh chi tiết mới tải lên
                if (DetailImages != null && DetailImages.Count > 0)
                {
                    if (existingProduct.ProductImages == null)
                    {
                        existingProduct.ProductImages = new List<ProductImage>();
                    }

                    foreach (var file in DetailImages)
                    {
                        if (file.Length > 0)
                        {
                            var detailUrl = await SaveImageAsync(file);
                            existingProduct.ProductImages.Add(new ProductImage { ImageUrl = detailUrl });
                        }
                    }
                }

                await _productRepository.UpdateAsync(existingProduct);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // Hiển thị trang xác nhận xóa sản phẩm
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // Xử lý xóa sản phẩm khỏi DB
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                // Xóa ảnh đại diện vật lý
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    DeleteImage(product.ImageUrl);
                }

                // Xóa tất cả ảnh chi tiết vật lý
                if (product.ProductImages != null && product.ProductImages.Count > 0)
                {
                    foreach (var img in product.ProductImages)
                    {
                        DeleteImage(img.ImageUrl);
                    }
                }

                await _productRepository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }

        // Xử lý xóa 1 ảnh chi tiết bằng AJAX từ trang Edit
        [HttpPost]
        public async Task<IActionResult> DeleteImageAjax(int id)
        {
            var image = await _context.ProductImages.FindAsync(id);
            if (image == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hình ảnh này trên hệ thống." });
            }

            try
            {
                // Xóa ảnh vật lý trên máy chủ
                DeleteImage(image.ImageUrl);

                // Xóa bản ghi trong DB
                _context.ProductImages.Remove(image);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // ===== HELPER: Lưu ảnh vào wwwroot/images/products =====
        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            // Tạo tên file duy nhất để tránh trùng
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var uploadPath = Path.Combine(_environment.WebRootPath, "images", "products");

            // Đảm bảo thư mục tồn tại
            Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            return "/images/products/" + fileName;
        }

        // ===== HELPER: Xóa ảnh khỏi server =====
        private void DeleteImage(string imageUrl)
        {
            var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}

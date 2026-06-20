using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _2387701131_NguyenPhiPhuc_TH4.Models;
using _2387701131_NguyenPhiPhuc_TH4.Repositories; // Đảm bảo gọi thư mục chứa các file Repository của bạn

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký chuỗi kết nối Database SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Cấu hình Identity với ApplicationUser mở rộng (Bài 4 - Trang 46)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false; // Tắt bắt buộc xác thực email
    options.Password.RequireDigit = false;          // Mật khẩu không bắt buộc chứa số
    options.Password.RequiredLength = 6;            // Độ dài tối thiểu 6 ký tự
    options.Password.RequireNonAlphanumeric = false; // Không bắt buộc ký tự đặc biệt
    options.Password.RequireUppercase = false;       // Không bắt buộc chữ in hoa
})
.AddDefaultUI() // Kích hoạt giao diện mặc định cho Identity (Login/Register)
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders(); // Thêm token providers cho xác thực

// 3. ĐĂNG KÝ CÁC DỊCH VỤ REPOSITORY (Bắt buộc phải có để chạy trang Product - Trang 56)
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddRazorPages(); // Yêu cầu bắt buộc để load các trang Login/Register từ Identity Scaffolding

// Thêm cấu hình Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// 4. Cấu hình Session (Bài 5 - Giỏ hàng)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// === SEED: Tạo Role Admin và tài khoản Admin mặc định khi khởi động ===
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    // Tạo role "Admin" nếu chưa tồn tại
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Tạo role "Customer" nếu chưa tồn tại
    if (!await roleManager.RoleExistsAsync("Customer"))
    {
        await roleManager.CreateAsync(new IdentityRole("Customer"));
    }

    // Tạo tài khoản Admin mặc định nếu chưa có
    var adminEmail = "admin@store.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "System",
            Address = "Hệ thống",
            Age = 30,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(adminUser, "Admin@123456");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Cấu hình đường ống xử lý HTTP (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API V1");
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); // Phải đặt trước UseRouting (Bài 5)

app.UseRouting();

// Thứ tự bắt buộc: Xác thực danh tính trước -> Phân quyền hành động sau (Trang 46)
app.UseAuthentication();
app.UseAuthorization();

// Định tuyến cho Area (Admin) - phải đặt TRƯỚC route mặc định
app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Cấu hình tuyến đường mặc định trỏ thẳng về trang danh sách sản phẩm
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.MapRazorPages(); // Map luồng xử lý giao diện đăng nhập/đăng ký tự động của Identity

app.Run();
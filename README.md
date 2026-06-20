# 🛒 Đồ Án Lập Trình Web: RESTful API & Giao Diện Hiện Đại

Dự án này được phát triển bằng **ASP.NET Core MVC** nhằm mục đích demo việc thiết kế RESTful API và tích hợp giao diện người dùng (Frontend) tương tác trực tiếp với API thông qua JavaScript (Fetch).

**Tác giả:** Nguyễn Phi Phúc - MSSV: 2387701131
**Môn học:** Thực hành Lập trình Web

---

## ✨ Tính Năng Nổi Bật

1. **RESTful API (Backend):**
   - Cung cấp các Endpoints chuẩn (GET, POST, PUT, DELETE) thông qua `ProductApiController`.
   - Kết nối cơ sở dữ liệu SQL Server với Entity Framework Core qua kiến trúc Repository Pattern (`IProductRepository`, `EFProductRepository`).
   - Ngăn chặn lỗi vòng lặp JSON (Reference Cycles) nhờ cấu hình trong `Program.cs`.

2. **Giao Diện Frontend (Client-side Rendering):**
   - Thiết kế chuẩn Premium với phong cách **Glassmorphism**, hiệu ứng mờ kính cực kỳ hiện đại.
   - Các tính năng Thêm / Xóa / Sửa / Đọc (CRUD) hoạt động hoàn toàn bằng Javascript `fetch` **không cần tải lại trang (reload)**.
   - Tích hợp **SweetAlert2** cho các thông báo Popup tương tác mượt mà thay vì `alert()` mặc định.
   - Màn hình Loading Overlay đẹp mắt xử lý bất đồng bộ khi gọi API.

3. **Swagger UI:**
   - Tích hợp sẵn tài liệu API Swagger. Giúp người dùng hoặc giảng viên dễ dàng kiểm tra, test (Try it out) các API mà không cần dùng phần mềm bên thứ 3 như Postman.

---

## 🚀 Hướng Dẫn Cài Đặt & Chạy Dự Án

### 1. Khởi động dự án
Mở Terminal/PowerShell tại thư mục chứa file `.csproj` và chạy lệnh sau:
```bash
dotnet build
dotnet run
```

### 2. Sử dụng các tính năng
- **Giao diện người dùng API:** Mở trình duyệt và truy cập vào đường dẫn trang chủ, trên thanh menu điều hướng chọn **API Sản phẩm**. Hoặc truy cập trực tiếp bằng URL:
  `https://localhost:<port>/ProductApiUi`
- **Giao diện Swagger:** Để xem và test API trực tiếp, truy cập:
  `https://localhost:<port>/swagger`

---

## 🛠️ Công Nghệ Sử Dụng

- **Backend:** C# / .NET Core / ASP.NET Core Web API / MVC
- **Database:** Entity Framework Core (SQL Server)
- **Frontend:** HTML5, CSS3, JavaScript (Fetch API), Bootstrap 5
- **Thư viện khác:** Swashbuckle (Swagger), SweetAlert2

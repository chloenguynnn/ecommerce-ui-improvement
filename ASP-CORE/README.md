# Nhi Cinema - Bài tập cá nhân ASP.NET Core MVC

**Học phần:** Phát triển ứng dụng WEB/TMĐT
**Giảng viên:** TS Nguyễn Mạnh Tuấn

> Trạng thái: mã nguồn trong `SourceCode/` và báo cáo trong `Report/` chưa được tải lên.

## Mục tiêu website
Xây dựng website bán vé xem phim trực tuyến: giới thiệu phim, quản lý phim và thể loại, giỏ hàng và đặt vé.

## Công nghệ
- ASP.NET Core MVC (.NET 10), Razor Views
- Entity Framework Core 10, SQL Server
- ASP.NET Core Identity (tài khoản người dùng)
- Bootstrap, jQuery
- Gửi email qua Gmail SMTP

## Chức năng
- Trang chủ giới thiệu phim, lọc theo thể loại
- Thêm, xem, sửa, xóa phim (có tải ảnh poster)
- Thêm, xem, sửa, xóa thể loại
- Giỏ hàng: thêm và xóa phim
- Đặt hàng (nhập thông tin người nhận) và lưu hóa đơn
- Đăng ký, đăng nhập

## Cấu trúc thư mục
```
ASP-CORE/
├── README.md
├── .gitignore
├── SourceCode/
│   └── appsettings.example.json
└── Report/
    └── images/        (ảnh minh chứng)
```
Mã nguồn dự án gồm các phần chính: `Controllers/`, `Models/`, `Views/`, `Data/`, `Migrations/`, `wwwroot/`.

## Cấu hình cơ sở dữ liệu
1. Chuẩn bị một SQL Server.
2. Trong `SourceCode/`, sao chép `appsettings.example.json` thành `appsettings.json`.
3. Điền chuỗi kết nối `ConnectionStrings:DefaultConnection` và thông tin `Email` của bạn.

`appsettings.json` đã được khai báo trong `.gitignore`. Không commit mật khẩu hoặc App Password.
Trên hosting, đặt cấu hình thật trực tiếp ở môi trường chạy.

## Cách chạy
Yêu cầu: .NET 10 SDK. Chạy trong thư mục chứa file `.csproj`:
```bash
dotnet restore
dotnet tool install --global dotnet-ef   # nếu chưa cài
dotnet ef database update
dotnet run
```
Mở địa chỉ được hiển thị trong terminal.

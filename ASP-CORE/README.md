# Nhi Cinema - Bài tập cá nhân ASP.NET Core MVC

**Học phần:** Phát triển ứng dụng WEB/TMĐT
**Giảng viên:** TS Nguyễn Mạnh Tuấn

**Sinh viên:** Nguyễn Trần Bảo Nhi - 31241021234
**Website:** http://chloenguyen.somee.com

> Báo cáo trong `Report/` chưa được tải lên.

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
- Giỏ hàng: thêm phim (thêm lại để tăng số lượng), xóa phim, tính thành tiền và tổng tiền
- Đặt vé: nhập và kiểm tra thông tin người nhận, lưu hóa đơn, gửi email thông báo
- Đăng ký, đăng nhập

## Cấu trúc thư mục
```
ASP-CORE/
├── README.md
├── .gitignore
├── SourceCode/
│   ├── Areas/  Controllers/  Data/  Extension/  Migrations/
│   ├── Models/  Properties/  Validation/  Views/  wwwroot/
│   ├── Program.cs
│   ├── 31241021234_NguyenTranBaoNhi.csproj
│   └── appsettings.example.json
└── Report/
    └── images/        (ảnh minh chứng)
```

## Cấu hình cơ sở dữ liệu
1. Chuẩn bị một SQL Server.
2. Trong `SourceCode/`, sao chép `appsettings.example.json` thành `appsettings.json`.
3. Điền chuỗi kết nối `ConnectionStrings:DefaultConnection` và thông tin `Email` của bạn.

`appsettings.json` đã được khai báo trong `.gitignore`. Không commit mật khẩu hoặc App Password.
Trên hosting, đặt cấu hình thật trực tiếp ở môi trường chạy.

## Cách chạy
Yêu cầu: .NET 10 SDK và SQL Server. Từ thư mục gốc của repository:
```bash
cd ASP-CORE/SourceCode
dotnet restore
dotnet tool install --global dotnet-ef   # nếu chưa cài
dotnet ef database update
dotnet run
```
Mở địa chỉ được hiển thị trong terminal.

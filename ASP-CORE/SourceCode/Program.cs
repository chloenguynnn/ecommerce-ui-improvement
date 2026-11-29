using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _31241021234_NguyenTranBaoNhi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Chỉ tài khoản quản trị được thêm, sửa, xóa phim và thể loại.
// Email quản trị lấy từ Admin:Email; nếu chưa khai báo thì dùng Email:Address.
var adminEmail = builder.Configuration["Admin:Email"];
if (string.IsNullOrWhiteSpace(adminEmail)) adminEmail = builder.Configuration["Email:Address"];
builder.Services.AddAuthorization(options =>
    options.AddPolicy("QuanTri", policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(context => !string.IsNullOrWhiteSpace(adminEmail) &&
            string.Equals(context.User.Identity?.Name, adminEmail, StringComparison.OrdinalIgnoreCase))));
builder.Services.AddSession(options =>
{
options.IdleTimeout = TimeSpan.FromMinutes(100);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _31241021234_NguyenTranBaoNhi.Models;

namespace _31241021234_NguyenTranBaoNhi.Data;

public class ApplicationDbContext : IdentityDbContext
{
public DbSet<Movie> Movies { get; set; }
public DbSet<Genre> Genres { get; set; }

public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
: base(options)
{
}
public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
public DbSet<HoaDon> HoaDons { get; set; }
public DbSet<ShippingDetail> ShippingDetails { get; set; }
}

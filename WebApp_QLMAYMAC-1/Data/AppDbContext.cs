using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<BoPhan> BoPhan { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<MauSac> MauSacs { get; set; }
        public DbSet<KichThuoc> KichThuocs { get; set; }
        public DbSet<SanPham_MauSac> SanPham_MauSacs { get; set; }
        public DbSet<SanPham_KichThuoc> SanPham_KichThuocs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bảng NhanVien và TaiKhoan có trigger → EF Core không được dùng OUTPUT clause
            modelBuilder.Entity<NhanVien>()
                .ToTable(tb => tb.HasTrigger("trg_NhanVien"));

            modelBuilder.Entity<TaiKhoan>()
                .ToTable(tb => tb.HasTrigger("trg_TaiKhoan"));

            modelBuilder.Entity<SanPham>()
                .ToTable(tb => tb.HasTrigger("trg_SanPham"));

            // Composite PKs cho bảng trung gian
            modelBuilder.Entity<SanPham_MauSac>()
                .HasKey(x => new { x.MaSanPham, x.MaMau });

            modelBuilder.Entity<SanPham_KichThuoc>()
                .HasKey(x => new { x.MaSanPham, x.MaSize });

            // TaiKhoan - NhanVien: 1-1
            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.MaNhanVien)
                .IsUnique();

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.TenDangNhap)
                .IsUnique();

            // NhanVien email unique
            modelBuilder.Entity<NhanVien>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // Collation UTF-8 cho database hi?n t?i
            modelBuilder.UseCollation("Vietnamese_100_CI_AS_SC_UTF8");
        }
    }
}

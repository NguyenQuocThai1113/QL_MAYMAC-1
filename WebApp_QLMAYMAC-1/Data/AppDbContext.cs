using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Nhân sự
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<BoPhan> BoPhan { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }

        // Sản phẩm & danh mục
        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<MauSac> MauSacs { get; set; }
        public DbSet<KichThuoc> KichThuocs { get; set; }
        public DbSet<SanPham_MauSac> SanPham_MauSacs { get; set; }
        public DbSet<SanPham_KichThuoc> SanPham_KichThuocs { get; set; }

        // Sản xuất & kiểm định
        public DbSet<SanPhamChiTiet> SanPhamChiTiets { get; set; }
        public DbSet<LichSuKiemDinh> LichSuKiemDinhs { get; set; }

        // Kho
        public DbSet<Kho> Khos { get; set; }
        public DbSet<PhieuNhapXuatKho> PhieuNhapXuatKhos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Trigger registrations (EF Core không dùng OUTPUT clause) ----------
            modelBuilder.Entity<NhanVien>()
                .ToTable(tb =>
                {
                    tb.HasTrigger("TR_NhanVien_KiemTraTruocKhiXoa");
                    tb.HasTrigger("TR_NhanVien_CapNhatThoiGian");
                });

            modelBuilder.Entity<TaiKhoan>()
                .ToTable(tb =>
                {
                    tb.HasTrigger("TR_TaiKhoan_BaoVeAdminCuoi");
                    tb.HasTrigger("TR_TaiKhoan_KiemTraNhanVienConLam");
                });

            modelBuilder.Entity<SanPham>()
                .ToTable(tb => tb.HasTrigger("TR_SanPham_CapNhatThoiGian"));

            modelBuilder.Entity<LoaiSanPham>()
                .ToTable(tb => tb.HasTrigger("TR_LoaiSanPham_KiemTraTruocKhiXoa"));

            modelBuilder.Entity<SanPhamChiTiet>()
                .ToTable(tb => tb.HasTrigger("TR_SPCT_KiemTraMauVaSize"));

            modelBuilder.Entity<LichSuKiemDinh>()
                .ToTable(tb => tb.HasTrigger("TR_LichSuKiemDinh_CapNhatLo"));

            modelBuilder.Entity<PhieuNhapXuatKho>()
                .ToTable(tb => tb.HasTrigger("TR_Phieu_CapNhatKho"));

            // ---------- Composite PKs ----------
            modelBuilder.Entity<SanPham_MauSac>()
                .HasKey(x => new { x.MaSanPham, x.MaMau });

            modelBuilder.Entity<SanPham_KichThuoc>()
                .HasKey(x => new { x.MaSanPham, x.MaSize });

            // ---------- Unique constraints ----------
            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.MaNhanVien).IsUnique();

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.TenDangNhap).IsUnique();

            modelBuilder.Entity<NhanVien>()
                .HasIndex(x => x.Email).IsUnique();

            // UQ Kho: (MaSanPham, MaMau, MaSize)
            modelBuilder.Entity<Kho>()
                .HasIndex(x => new { x.MaSanPham, x.MaMau, x.MaSize }).IsUnique();

            // UQ LichSuKiemDinh: (MaChiTiet, LanKiemDinh)
            modelBuilder.Entity<LichSuKiemDinh>()
                .HasIndex(x => new { x.MaChiTiet, x.LanKiemDinh }).IsUnique();

            // ---------- SanPhamChiTiet: nhiều FK đến NhanVien ----------
            modelBuilder.Entity<SanPhamChiTiet>()
                .HasOne(s => s.NguoiSanXuat)
                .WithMany()
                .HasForeignKey(s => s.NguoiSanXuatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SanPhamChiTiet>()
                .HasOne(s => s.NguoiKiemDinh)
                .WithMany()
                .HasForeignKey(s => s.NguoiKiemDinhId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SanPhamChiTiet>()
                .HasOne(s => s.NguoiSuaLoi)
                .WithMany()
                .HasForeignKey(s => s.NguoiSuaLoiId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- LichSuKiemDinh FK ----------
            modelBuilder.Entity<LichSuKiemDinh>()
                .HasOne(l => l.NguoiKiemDinh)
                .WithMany()
                .HasForeignKey(l => l.NguoiKiemDinhId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- PhieuNhapXuatKho FK ----------
            modelBuilder.Entity<PhieuNhapXuatKho>()
                .HasOne(p => p.NguoiLap)
                .WithMany()
                .HasForeignKey(p => p.NguoiLapId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Collation ----------
            modelBuilder.UseCollation("Vietnamese_100_CI_AS_SC_UTF8");
        }
    }
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApp_QLMAYMAC_1.Models;

public partial class QuanLySanXuatPhanPhoiContext : DbContext
{
    public QuanLySanXuatPhanPhoiContext()
    {
    }

    public QuanLySanXuatPhanPhoiContext(DbContextOptions<QuanLySanXuatPhanPhoiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BoPhan> BoPhans { get; set; }

    public virtual DbSet<ChucVu> ChucVus { get; set; }

    public virtual DbSet<DonDatHang> DonDatHangs { get; set; }

    public virtual DbSet<DonDatHangChiTiet> DonDatHangChiTiets { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<Kho> Khos { get; set; }

    public virtual DbSet<KichThuoc> KichThuocs { get; set; }

    public virtual DbSet<LoSanXuat> LoSanXuats { get; set; }

    public virtual DbSet<LoSanXuatChiTiet> LoSanXuatChiTiets { get; set; }

    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

    public virtual DbSet<MauSac> MauSacs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhieuGiaoHang> PhieuGiaoHangs { get; set; }

    public virtual DbSet<PhieuGiaoHangChiTiet> PhieuGiaoHangChiTiets { get; set; }

    public virtual DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }

    public virtual DbSet<PhieuNhapKhoChiTiet> PhieuNhapKhoChiTiets { get; set; }

    public virtual DbSet<PhieuXuatKho> PhieuXuatKhos { get; set; }

    public virtual DbSet<PhieuXuatKhoChiTiet> PhieuXuatKhoChiTiets { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SanPhamChiTiet> SanPhamChiTiets { get; set; }

    public virtual DbSet<SanPhamFileHinhAnh> SanPhamHinhAnhs { get; set; }

    public virtual DbSet<SanPhamFileThietKe> SanPhamThietKes { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=FV217\\SQLEXPRESSNQT;Initial Catalog=QuanLySanXuatPhanPhoi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_100_CI_AS_SC_UTF8");

        modelBuilder.Entity<BoPhan>(entity =>
        {
            entity.HasKey(e => e.MaBoPhan);

            entity.ToTable("BoPhan");

            entity.Property(e => e.TenBoPhan).HasMaxLength(100);
        });

        modelBuilder.Entity<ChucVu>(entity =>
        {
            entity.HasKey(e => e.MaChucVu);

            entity.ToTable("ChucVu");

            entity.Property(e => e.TenChucVu).HasMaxLength(100);
        });

        modelBuilder.Entity<DonDatHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang);

            entity.ToTable("DonDatHang", tb =>
                {
                    tb.HasTrigger("TR_DonDatHang_CamHuySaiLuc");
                    tb.HasTrigger("TR_DonDatHang_CountKhachHang");
                });

            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(250);
            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.NgayHenGiao).HasColumnType("datetime");
            entity.Property(e => e.NguoiLapDon).HasMaxLength(100);
            entity.Property(e => e.NguoiLapDonId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TenKh)
                .HasMaxLength(150)
                .HasColumnName("TenKH");
            entity.Property(e => e.ThoiGianDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.DonDatHangs)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DDH_KhachHang");

            entity.HasOne(d => d.NguoiLapDonNavigation).WithMany(p => p.DonDatHangs)
                .HasForeignKey(d => d.NguoiLapDonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DDH_NhanVien");
        });

        modelBuilder.Entity<DonDatHangChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.MaDonHang, e.MaSpct });

            entity.ToTable("DonDatHang_ChiTiet");

            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.SoLuongConLai).HasComputedColumnSql("([SoLuongDat]-[SoLuongDaGiao])", false);

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.DonDatHangChiTiets)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK_DDHCT_DonHang");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.DonDatHangChiTiets)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DDHCT_SPCT");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKh);

            entity.ToTable("KhachHang", tb => tb.HasTrigger("TR_KhachHang_CamXoaKhiCoDon"));

            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.TenKh)
                .HasMaxLength(150)
                .HasColumnName("TenKH");
        });

        modelBuilder.Entity<Kho>(entity =>
        {
            entity.HasKey(e => new { e.MaLo, e.MaSpct });

            entity.ToTable("Kho", tb => tb.HasTrigger("TR_Kho_AutoChotLo"));

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.SoLuongQcdat).HasColumnName("SoLuongQCDat");
            entity.Property(e => e.SoLuongQcloi).HasColumnName("SoLuongQCLoi");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.Khos)
                .HasForeignKey(d => d.MaLo)
                .HasConstraintName("FK_Kho_LoSanXuat");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.Khos)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kho_SPCT");
        });

        modelBuilder.Entity<KichThuoc>(entity =>
        {
            entity.HasKey(e => e.MaKichThuoc);

            entity.ToTable("KichThuoc");

            entity.Property(e => e.TenKichThuoc).HasMaxLength(20);
        });

        modelBuilder.Entity<LoSanXuat>(entity =>
        {
            entity.HasKey(e => e.MaLo);

            entity.ToTable("LoSanXuat", tb =>
                {
                    tb.HasTrigger("TR_LoSanXuat_AutoSyncDonHang");
                    tb.HasTrigger("TR_LoSanXuat_BaoVeMasterHeader");
                    tb.HasTrigger("TR_LoSanXuat_CamXoaLoDaChot");
                });

            entity.HasIndex(e => e.MaDonHang, "UQ_LoSX_MaDonHang").IsUnique();

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NgayTaoLo)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiTaoLoId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.MaDonHangNavigation).WithOne(p => p.LoSanXuat)
                .HasForeignKey<LoSanXuat>(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoSX_DonHang");

            entity.HasOne(d => d.NguoiTaoLo).WithMany(p => p.LoSanXuats)
                .HasForeignKey(d => d.NguoiTaoLoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoSX_NhanVien");
        });

        modelBuilder.Entity<LoSanXuatChiTiet>(entity =>
        {
            entity.HasKey(e => e.MaChiTietLo);

            entity.ToTable("LoSanXuat_ChiTiet", tb =>
                {
                    tb.HasTrigger("TR_LoSanXuat_ChiTiet_BaoVeLoDaChot");
                    tb.HasTrigger("TR_LoSanXuat_ChiTiet_InitKho");
                });

            entity.HasIndex(e => new { e.MaLo, e.MaSpct }, "UQ_LSXCT_CauHinh").IsUnique();

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.LoSanXuatChiTiets)
                .HasForeignKey(d => d.MaLo)
                .HasConstraintName("FK_LSXCT_LoSanXuat");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.LoSanXuatChiTiets)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSXCT_SPCT");
        });

        modelBuilder.Entity<LoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.MaLoai);

            entity.ToTable("LoaiSanPham", tb => tb.HasTrigger("TR_LoaiSanPham_SoftDelete"));

            entity.Property(e => e.MoTa).HasMaxLength(300);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
        });

        modelBuilder.Entity<MauSac>(entity =>
        {
            entity.HasKey(e => e.MaMau);

            entity.ToTable("MauSac");

            entity.Property(e => e.TenMau).HasMaxLength(50);
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien);

            entity.ToTable("NhanVien", tb => tb.HasTrigger("TR_NhanVien_ValidateDelete"));

            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.HoTen).HasMaxLength(100);

            entity.HasOne(d => d.MaBoPhanNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaBoPhan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NhanVien_BoPhan");

            entity.HasOne(d => d.MaChucVuNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaChucVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NhanVien_ChucVu");
        });

        modelBuilder.Entity<PhieuGiaoHang>(entity =>
        {
            entity.HasKey(e => e.MaPhieuGiao);

            entity.ToTable("PhieuGiaoHang", tb => tb.HasTrigger("TR_PhieuGiaoHang_MasterUpdate"));

            entity.HasIndex(e => e.MaPhieuXuat, "UQ_PGH_PhieuXuat").IsUnique();

            entity.Property(e => e.MaPhieuGiao)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(250);
            entity.Property(e => e.GhiChu).HasMaxLength(300);
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaNv)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaNV");
            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenKh)
                .HasMaxLength(150)
                .HasColumnName("TenKH");
            entity.Property(e => e.TenNguoiGiao).HasMaxLength(100);

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.PhieuGiaoHangs)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_DonHang");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuGiaoHangs)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_LoSX");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.PhieuGiaoHangs)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_NhanVien");

            entity.HasOne(d => d.MaPhieuXuatNavigation).WithOne(p => p.PhieuGiaoHang)
                .HasForeignKey<PhieuGiaoHang>(d => d.MaPhieuXuat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_PhieuXuat");
        });

        modelBuilder.Entity<PhieuGiaoHangChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuGiao, e.MaSpct });

            entity.ToTable("PhieuGiaoHang_ChiTiet");

            entity.Property(e => e.MaPhieuGiao)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.SoLuongChuaGiao).HasComputedColumnSql("([SoLuongCanGiao]-[SoLuongThucTe])", false);

            entity.HasOne(d => d.MaPhieuGiaoNavigation).WithMany(p => p.PhieuGiaoHangChiTiets)
                .HasForeignKey(d => d.MaPhieuGiao)
                .HasConstraintName("FK_PGHCT_PhieuGiao");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.PhieuGiaoHangChiTiets)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGHCT_SPCT");
        });

        modelBuilder.Entity<PhieuNhapKho>(entity =>
        {
            entity.HasKey(e => e.MaPhieuNhap);

            entity.ToTable("PhieuNhapKho");

            entity.Property(e => e.MaPhieuNhap)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.LoaiPhieuNhap).HasMaxLength(100);
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiLapId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_DonHang");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_LoSanXuat");

            entity.HasOne(d => d.NguoiLap).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.NguoiLapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_NhanVien");
        });

        modelBuilder.Entity<PhieuNhapKhoChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuNhap, e.MaSpct });

            entity.ToTable("PhieuNhapKho_ChiTiet", tb => tb.HasTrigger("TR_PhieuNhapKho_XuLy"));

            entity.Property(e => e.MaPhieuNhap)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaPhieuNhapNavigation).WithMany(p => p.PhieuNhapKhoChiTiets)
                .HasForeignKey(d => d.MaPhieuNhap)
                .HasConstraintName("FK_PNKCT_Phieu");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.PhieuNhapKhoChiTiets)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNKCT_SPCT");
        });

        modelBuilder.Entity<PhieuXuatKho>(entity =>
        {
            entity.HasKey(e => e.MaPhieuXuat);

            entity.ToTable("PhieuXuatKho", tb => tb.HasTrigger("TR_PhieuXuatKho_SafeDelete"));

            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.LoaiPhieuXuat).HasMaxLength(100);
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiLapId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_DonHang");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_LoSanXuat");

            entity.HasOne(d => d.NguoiLap).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.NguoiLapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_NhanVien");
        });

        modelBuilder.Entity<PhieuXuatKhoChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuXuat, e.MaSpct });

            entity.ToTable("PhieuXuatKho_ChiTiet", tb => tb.HasTrigger("TR_PhieuXuatKho_XuLy"));

            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaPhieuXuatNavigation).WithMany(p => p.PhieuXuatKhoChiTiets)
                .HasForeignKey(d => d.MaPhieuXuat)
                .HasConstraintName("FK_PXKCT_Phieu");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.PhieuXuatKhoChiTiets)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXKCT_SPCT");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham);

            entity.ToTable("SanPham");

            entity.Property(e => e.MaSanPham)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DonVi).HasMaxLength(30);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.TenSanPham).HasMaxLength(150);

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaLoai)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_LoaiSP");
        });

        modelBuilder.Entity<SanPhamChiTiet>(entity =>
        {
            entity.HasKey(e => e.MaSpct);

            entity.ToTable("SanPhamChiTiet");

            entity.HasIndex(e => new { e.MaSanPham, e.MaMau, e.MaKichThuoc }, "UQ_SPCT_CauHinh").IsUnique();

            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TenSpct)
                .HasMaxLength(200)
                .HasColumnName("TenSPCT");

            entity.HasOne(d => d.MaKichThuocNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaKichThuoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_KichThuoc");

            entity.HasOne(d => d.MaMauNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaMau)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_MauSac");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_SanPham");
        });

        modelBuilder.Entity<SanPhamFileHinhAnh>(entity =>
        {
            entity.HasKey(e => e.MaHinhAnh);

            entity.ToTable("SanPham_FileHinhAnh");

            entity.HasIndex(e => e.MaSanPham, "IX_SPHA_MotAnhChinh")
                .IsUnique()
                .HasFilter("([LaAnhChinh]=(1))");

            entity.Property(e => e.DuongDan).HasMaxLength(500);
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SanPhamFileHinhAnhs)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK_SPHA_SanPham");
        });

        modelBuilder.Entity<SanPhamFileThietKe>(entity =>
        {
            entity.HasKey(e => e.MaThietKe);

            entity.ToTable("SanPham_FileThietKe");

            entity.Property(e => e.DuongDan).HasMaxLength(500);
            entity.Property(e => e.LoaiFile)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenTaiLieu).HasMaxLength(150);

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SanPhamFileThietKes)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK_SPTK_SanPham");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien);

            entity.ToTable("TaiKhoan", tb => tb.HasTrigger("TR_TaiKhoan_BaoVeAdminCuoi"));

            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MatKhau)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasDefaultValue("$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2");

            entity.HasOne(d => d.MaNhanVienNavigation).WithOne(p => p.TaiKhoan)
                .HasForeignKey<TaiKhoan>(d => d.MaNhanVien)
                .HasConstraintName("FK_TaiKhoan_NhanVien");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

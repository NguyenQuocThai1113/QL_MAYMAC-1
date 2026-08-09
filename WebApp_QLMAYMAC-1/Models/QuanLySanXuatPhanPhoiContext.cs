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

    public virtual DbSet<ChiTietDonDatHang> ChiTietDonDatHangs { get; set; }

    public virtual DbSet<ChiTietLoSanXuat> ChiTietLoSanXuats { get; set; }

    public virtual DbSet<ChiTietLoTonKho> ChiTietLoTonKhos { get; set; }

    public virtual DbSet<ChiTietPhieuGiao> ChiTietPhieuGiaos { get; set; }

    public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

    public virtual DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }

    public virtual DbSet<ChucVu> ChucVus { get; set; }

    public virtual DbSet<DiaChiDoanhNghiep> DiaChiDoanhNghieps { get; set; }

    public virtual DbSet<DonDatHang> DonDatHangs { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<KichThuoc> KichThuocs { get; set; }

    public virtual DbSet<LoSanXuat> LoSanXuats { get; set; }

    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

    public virtual DbSet<MauSac> MauSacs { get; set; }

    public virtual DbSet<NguoiDaiDien> NguoiDaiDiens { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhieuGiaoHang> PhieuGiaoHangs { get; set; }

    public virtual DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }

    public virtual DbSet<PhieuXuatKho> PhieuXuatKhos { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SanPhamChiTiet> SanPhamChiTiets { get; set; }

    public virtual DbSet<SanPhamFileThietKe> SanPhamFileThietKes { get; set; }

    public virtual DbSet<SanPhamHinhAnh> SanPhamHinhAnhs { get; set; }

    public virtual DbSet<SoDienThoaiDoanhNghiep> SoDienThoaiDoanhNghieps { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<VChiTietLoTonKho> VChiTietLoTonKhos { get; set; }

    public virtual DbSet<VLoTonKhoTong> VLoTonKhoTongs { get; set; }

    public virtual DbSet<VNhanVien> VNhanViens { get; set; }

    public virtual DbSet<VSanPham> VSanPhams { get; set; }

    public virtual DbSet<VSanPhamChiTiet> VSanPhamChiTiets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=FV217\\SQLEXPRESSNQT;Initial Catalog=QuanLySanXuatPhanPhoi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_100_CI_AS_SC_UTF8");

        modelBuilder.Entity<BoPhan>(entity =>
        {
            entity.HasKey(e => e.MaBoPhan);

            entity.ToTable("BO_PHAN");

            entity.Property(e => e.TenBoPhan).HasMaxLength(100);
        });

        modelBuilder.Entity<ChiTietDonDatHang>(entity =>
        {
            entity.HasKey(e => new { e.MaDonDatHang, e.MaSpct });

            entity.ToTable("CHI_TIET_DON_DAT_HANG");

            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaDonDatHangNavigation).WithMany(p => p.ChiTietDonDatHangs)
                .HasForeignKey(d => d.MaDonDatHang)
                .HasConstraintName("FK_CTDDH_DON_DAT_HANG");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietDonDatHangs)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDDH_SPCT");
        });

        modelBuilder.Entity<ChiTietLoSanXuat>(entity =>
        {
            entity.HasKey(e => new { e.MaLo, e.MaSpct });

            entity.ToTable("CHI_TIET_LO_SAN_XUAT");

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.ChiTietLoSanXuats)
                .HasForeignKey(d => d.MaLo)
                .HasConstraintName("FK_CTLSX_LO_SAN_XUAT");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietLoSanXuats)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTLSX_SPCT");
        });

        modelBuilder.Entity<ChiTietLoTonKho>(entity =>
        {
            entity.HasKey(e => new { e.MaLo, e.MaSpct });

            entity.ToTable("CHI_TIET_LO_TON_KHO");

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.SoLuongTonKhoThat).HasComputedColumnSql("([SoLuongNhapKho]-[SoLuongXuatKho])", false);

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.ChiTietLoTonKhos)
                .HasForeignKey(d => d.MaLo)
                .HasConstraintName("FK_CTLTK_LO_SAN_XUAT");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietLoTonKhos)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTLTK_SPCT");
        });

        modelBuilder.Entity<ChiTietPhieuGiao>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuGiao, e.MaSpct });

            entity.ToTable("CHI_TIET_PHIEU_GIAO");

            entity.Property(e => e.MaPhieuGiao)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaPhieuGiaoNavigation).WithMany(p => p.ChiTietPhieuGiaos)
                .HasForeignKey(d => d.MaPhieuGiao)
                .HasConstraintName("FK_CTPG_PHIEU_GIAO");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietPhieuGiaos)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPG_SPCT");
        });

        modelBuilder.Entity<ChiTietPhieuNhap>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuNhap, e.MaSpct });

            entity.ToTable("CHI_TIET_PHIEU_NHAP", tb => tb.HasTrigger("TR_CHI_TIET_PHIEU_NHAP_AFTER_INSERT"));

            entity.Property(e => e.MaPhieuNhap)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaPhieuNhapNavigation).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.MaPhieuNhap)
                .HasConstraintName("FK_CTPN_PHIEU_NHAP");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPN_SPCT");
        });

        modelBuilder.Entity<ChiTietPhieuXuat>(entity =>
        {
            entity.HasKey(e => new { e.MaPhieuXuat, e.MaSpct });

            entity.ToTable("CHI_TIET_PHIEU_XUAT", tb => tb.HasTrigger("TR_CHI_TIET_PHIEU_XUAT_AFTER_INSERT"));

            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");

            entity.HasOne(d => d.MaPhieuXuatNavigation).WithMany(p => p.ChiTietPhieuXuats)
                .HasForeignKey(d => d.MaPhieuXuat)
                .HasConstraintName("FK_CTPX_PHIEU_XUAT");

            entity.HasOne(d => d.MaSpctNavigation).WithMany(p => p.ChiTietPhieuXuats)
                .HasForeignKey(d => d.MaSpct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPX_SPCT");
        });

        modelBuilder.Entity<ChucVu>(entity =>
        {
            entity.HasKey(e => e.MaChucVu);

            entity.ToTable("CHUC_VU");

            entity.Property(e => e.TenChucVu).HasMaxLength(100);
        });

        modelBuilder.Entity<DiaChiDoanhNghiep>(entity =>
        {
            entity.HasKey(e => e.MaDiaChi);

            entity.ToTable("DIA_CHI_DOANH_NGHIEP");

            entity.Property(e => e.DiaChi).HasMaxLength(300);
            entity.Property(e => e.MaKh).HasColumnName("MaKH");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.DiaChiDoanhNghieps)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DCDN_KHACH_HANG");
        });

        modelBuilder.Entity<DonDatHang>(entity =>
        {
            entity.HasKey(e => e.MaDonDatHang);

            entity.ToTable("DON_DAT_HANG", tb =>
                {
                    tb.HasTrigger("TR_DON_DAT_HANG_AFTER_INSERT");
                    tb.HasTrigger("TR_DON_DAT_HANG_BEFORE_UPDATE");
                });

            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.NgayHenGiao).HasColumnType("datetime");
            entity.Property(e => e.NguoiLapDon).HasMaxLength(100);
            entity.Property(e => e.NguoiLapDonId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TenNguoiDaiDien).HasMaxLength(100);
            entity.Property(e => e.ThoiGianTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.DonDatHangs)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DDH_KHACH_HANG");

            entity.HasOne(d => d.NguoiLapDonNavigation).WithMany(p => p.DonDatHangs)
                .HasForeignKey(d => d.NguoiLapDonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DDH_NHAN_VIEN");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKh);

            entity.ToTable("KHACH_HANG");

            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.TenKh)
                .HasMaxLength(150)
                .HasColumnName("TenKH");
        });

        modelBuilder.Entity<KichThuoc>(entity =>
        {
            entity.HasKey(e => e.MaKichThuoc);

            entity.ToTable("KICH_THUOC");

            entity.Property(e => e.TenKichThuoc).HasMaxLength(20);
        });

        modelBuilder.Entity<LoSanXuat>(entity =>
        {
            entity.HasKey(e => e.MaLo);

            entity.ToTable("LO_SAN_XUAT", tb => tb.HasTrigger("TR_LO_SAN_XUAT_AFTER_INSERT"));

            entity.HasIndex(e => e.MaDonDatHang, "UQ_LSX_MaDonDatHang").IsUnique();

            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NguoiTaoLo).HasMaxLength(100);
            entity.Property(e => e.NguoiTaoLoId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SoSpct).HasColumnName("SoSPCT");
            entity.Property(e => e.ThoiGianTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDonDatHangNavigation).WithOne(p => p.LoSanXuat)
                .HasForeignKey<LoSanXuat>(d => d.MaDonDatHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSX_DON_DAT_HANG");

            entity.HasOne(d => d.NguoiTaoLoNavigation).WithMany(p => p.LoSanXuats)
                .HasForeignKey(d => d.NguoiTaoLoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSX_NHAN_VIEN");
        });

        modelBuilder.Entity<LoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.MaLoai);

            entity.ToTable("LOAI_SAN_PHAM");

            entity.Property(e => e.MaLoai)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(300);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenLoai).HasMaxLength(100);
        });

        modelBuilder.Entity<MauSac>(entity =>
        {
            entity.HasKey(e => e.MaMau);

            entity.ToTable("MAU_SAC");

            entity.Property(e => e.TenMau).HasMaxLength(50);
        });

        modelBuilder.Entity<NguoiDaiDien>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDaiDien);

            entity.ToTable("NGUOI_DAI_DIEN");

            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.TenNguoiDaiDien).HasMaxLength(100);

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.NguoiDaiDiens)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NDD_KHACH_HANG");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv);

            entity.ToTable("NHAN_VIEN", tb => tb.HasTrigger("TR_NHAN_VIEN_VALIDATE_DELETE"));

            entity.Property(e => e.MaNv)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaNV");
            entity.Property(e => e.DiaChi).HasMaxLength(300);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.MaBoPhanNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaBoPhan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NHAN_VIEN_BO_PHAN");

            entity.HasOne(d => d.MaChucVuNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaChucVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NHAN_VIEN_CHUC_VU");
        });

        modelBuilder.Entity<PhieuGiaoHang>(entity =>
        {
            entity.HasKey(e => e.MaPhieuGiao);

            entity.ToTable("PHIEU_GIAO_HANG", tb => tb.HasTrigger("TR_PHIEU_GIAO_HANG_AFTER_UPDATE"));

            entity.HasIndex(e => e.MaPhieuXuat, "UQ_PGH_MaPhieuXuat").IsUnique();

            entity.Property(e => e.MaPhieuGiao)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(300);
            entity.Property(e => e.GhiChuChuyenDi).HasMaxLength(500);
            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanVienGiaoHang)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NguoiLapPhieu).HasMaxLength(100);
            entity.Property(e => e.NguoiLapPhieuId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TenKh)
                .HasMaxLength(150)
                .HasColumnName("TenKH");
            entity.Property(e => e.TenNguoiDaiDien).HasMaxLength(100);
            entity.Property(e => e.TenNhanVienGiaoHang).HasMaxLength(100);
            entity.Property(e => e.ThoiGianLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDonDatHangNavigation).WithMany(p => p.PhieuGiaoHangs)
                .HasForeignKey(d => d.MaDonDatHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_DON_DAT_HANG");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuGiaoHangs)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_LO_SAN_XUAT");

            entity.HasOne(d => d.MaNhanVienGiaoHangNavigation).WithMany(p => p.PhieuGiaoHangMaNhanVienGiaoHangNavigations)
                .HasForeignKey(d => d.MaNhanVienGiaoHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_NV_GIAO");

            entity.HasOne(d => d.MaPhieuXuatNavigation).WithOne(p => p.PhieuGiaoHang)
                .HasForeignKey<PhieuGiaoHang>(d => d.MaPhieuXuat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_PHIEU_XUAT");

            entity.HasOne(d => d.NguoiLapPhieuNavigation).WithMany(p => p.PhieuGiaoHangNguoiLapPhieuNavigations)
                .HasForeignKey(d => d.NguoiLapPhieuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PGH_NGUOI_LAP");
        });

        modelBuilder.Entity<PhieuNhapKho>(entity =>
        {
            entity.HasKey(e => e.MaPhieuNhap);

            entity.ToTable("PHIEU_NHAP_KHO", tb => tb.HasTrigger("TR_PHIEU_NHAP_KHO_VALIDATION"));

            entity.Property(e => e.MaPhieuNhap)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LoaiNhanPhieuNhap).HasMaxLength(100);
            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaPhieuGiaoHoanTra)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NguoiLapPhieu).HasMaxLength(100);
            entity.Property(e => e.NguoiLapPhieuId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ThoiGianLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDonDatHangNavigation).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.MaDonDatHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_DON_DAT_HANG");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_LO_SAN_XUAT");

            entity.HasOne(d => d.NguoiLapPhieuNavigation).WithMany(p => p.PhieuNhapKhos)
                .HasForeignKey(d => d.NguoiLapPhieuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_NHAN_VIEN");
        });

        modelBuilder.Entity<PhieuXuatKho>(entity =>
        {
            entity.HasKey(e => e.MaPhieuXuat);

            entity.ToTable("PHIEU_XUAT_KHO", tb => tb.HasTrigger("TR_PHIEU_XUAT_KHO_INSTEAD_OF_DELETE"));

            entity.Property(e => e.MaPhieuXuat)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LoaiNhanPhieuXuat).HasMaxLength(100);
            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NguoiLapPhieu).HasMaxLength(100);
            entity.Property(e => e.NguoiLapPhieuId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ThoiGianLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDonDatHangNavigation).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.MaDonDatHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_DON_DAT_HANG");

            entity.HasOne(d => d.MaLoNavigation).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.MaLo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_LO_SAN_XUAT");

            entity.HasOne(d => d.NguoiLapPhieuNavigation).WithMany(p => p.PhieuXuatKhos)
                .HasForeignKey(d => d.NguoiLapPhieuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PXK_NHAN_VIEN");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSp);

            entity.ToTable("SAN_PHAM");

            entity.Property(e => e.MaSp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSP");
            entity.Property(e => e.DonVi).HasMaxLength(30);
            entity.Property(e => e.MaLoai)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenSp)
                .HasMaxLength(150)
                .HasColumnName("TenSP");

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaLoai)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SAN_PHAM_LOAI_SP");
        });

        modelBuilder.Entity<SanPhamChiTiet>(entity =>
        {
            entity.HasKey(e => e.MaSpct);

            entity.ToTable("SAN_PHAM_CHI_TIET");

            entity.HasIndex(e => new { e.MaSp, e.MaMau, e.MaKichThuoc }, "UQ_SPCT_CauHinh").IsUnique();

            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.MaSp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSP");
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenSpct)
                .HasMaxLength(200)
                .HasColumnName("TenSPCT");

            entity.HasOne(d => d.MaKichThuocNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaKichThuoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_KICH_THUOC");

            entity.HasOne(d => d.MaMauNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaMau)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_MAU_SAC");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.MaSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCT_SAN_PHAM");
        });

        modelBuilder.Entity<SanPhamFileThietKe>(entity =>
        {
            entity.HasKey(e => e.MaThietKe);

            entity.ToTable("SAN_PHAM_FILE_THIET_KE");

            entity.Property(e => e.DuongDan).HasMaxLength(500);
            entity.Property(e => e.LoaiFile)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaSp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSP");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenTaiLieu).HasMaxLength(150);

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.SanPhamFileThietKes)
                .HasForeignKey(d => d.MaSp)
                .HasConstraintName("FK_SPFTK_SAN_PHAM");
        });

        modelBuilder.Entity<SanPhamHinhAnh>(entity =>
        {
            entity.HasKey(e => e.MaHinhAnh);

            entity.ToTable("SAN_PHAM_HINH_ANH");

            entity.HasIndex(e => e.MaSp, "IX_SPHA_MotAnhChinh")
                .IsUnique()
                .HasFilter("([LaAnhChinh]=(1))");

            entity.Property(e => e.DuongDan).HasMaxLength(500);
            entity.Property(e => e.MaSp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSP");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            //entity.HasOne(d => d.MaSpNavigation).WithOne(p => p.SanPhamHinhAnh)
            //    .HasForeignKey<SanPhamHinhAnh>(d => d.MaSp)
            //    .HasConstraintName("FK_SPHA_SAN_PHAM");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.SanPhamHinhAnhs)
                .HasForeignKey(d => d.MaSp) // Xóa <SanPhamHinhAnh> đi
                .HasConstraintName("FK_SPHA_SAN_PHAM");
        });

        modelBuilder.Entity<SoDienThoaiDoanhNghiep>(entity =>
        {
            entity.HasKey(e => e.MaSoDienThoai);

            entity.ToTable("SO_DIEN_THOAI_DOANH_NGHIEP");

            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.SoDienThoaiDoanhNghieps)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDT_KHACH_HANG");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaNv);

            entity.ToTable("TAI_KHOAN", tb => tb.HasTrigger("TR_TAI_KHOAN_BAO_VE_ADMIN_CUOI"));

            entity.Property(e => e.MaNv)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaNV");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasDefaultValue("$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2");
            entity.Property(e => e.TrangThaiTk).HasColumnName("TrangThaiTK");

            entity.HasOne(d => d.MaNvNavigation).WithOne(p => p.TaiKhoan)
                .HasForeignKey<TaiKhoan>(d => d.MaNv)
                .HasConstraintName("FK_TAI_KHOAN_NHAN_VIEN");
        });

        modelBuilder.Entity<VChiTietLoTonKho>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CHI_TIET_LO_TON_KHO");

            entity.Property(e => e.DonVi).HasMaxLength(30);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.TenSpct)
                .HasMaxLength(200)
                .HasColumnName("TenSPCT");
        });

        modelBuilder.Entity<VLoTonKhoTong>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_LO_TON_KHO_TONG");

            entity.Property(e => e.MaDonDatHang)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.MaLo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.SoSpct).HasColumnName("SoSPCT");
            entity.Property(e => e.ThoiGianTao).HasColumnType("datetime");
        });

        modelBuilder.Entity<VNhanVien>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_NHAN_VIEN");

            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaNv)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaNV");
            entity.Property(e => e.TenBoPhan).HasMaxLength(100);
            entity.Property(e => e.TenChucVu).HasMaxLength(100);
            entity.Property(e => e.TrangThaiTk).HasColumnName("TrangThaiTK");
        });

        modelBuilder.Entity<VSanPham>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SAN_PHAM");

            entity.Property(e => e.AnhChinh).HasMaxLength(500);
            entity.Property(e => e.DanhSachFile).HasMaxLength(4000);
            entity.Property(e => e.DonVi).HasMaxLength(30);
            entity.Property(e => e.MaSp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSP");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
            entity.Property(e => e.TenSp)
                .HasMaxLength(150)
                .HasColumnName("TenSP");
        });

        modelBuilder.Entity<VSanPhamChiTiet>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SAN_PHAM_CHI_TIET");

            entity.Property(e => e.DonVi).HasMaxLength(30);
            entity.Property(e => e.MaSpct)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MaSPCT");
            entity.Property(e => e.TenKichThuoc).HasMaxLength(20);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
            entity.Property(e => e.TenMau).HasMaxLength(50);
            entity.Property(e => e.TenSp)
                .HasMaxLength(150)
                .HasColumnName("TenSP");
            entity.Property(e => e.TenSpct)
                .HasMaxLength(200)
                .HasColumnName("TenSPCT");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

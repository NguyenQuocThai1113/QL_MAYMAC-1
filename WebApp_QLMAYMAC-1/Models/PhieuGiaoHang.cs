using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuGiaoHang
{
    public string MaPhieuGiao { get; set; } = null!;

    public string MaDonDatHang { get; set; } = null!;

    public string MaPhieuXuat { get; set; } = null!;

    public string MaLo { get; set; } = null!;

    public string TenKh { get; set; } = null!;

    public string TenNguoiDaiDien { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string DiaChiGiaoHang { get; set; } = null!;

    public string NguoiLapPhieuId { get; set; } = null!;

    public string NguoiLapPhieu { get; set; } = null!;

    public string MaNhanVienGiaoHang { get; set; } = null!;

    public string TenNhanVienGiaoHang { get; set; } = null!;

    public byte TrangThaiGiaoHang { get; set; }

    public DateTime ThoiGianLap { get; set; }

    public string? GhiChuChuyenDi { get; set; }

    public virtual ICollection<ChiTietPhieuGiao> ChiTietPhieuGiaos { get; set; } = new List<ChiTietPhieuGiao>();

    public virtual DonDatHang MaDonDatHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien MaNhanVienGiaoHangNavigation { get; set; } = null!;

    public virtual PhieuXuatKho MaPhieuXuatNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLapPhieuNavigation { get; set; } = null!;
}

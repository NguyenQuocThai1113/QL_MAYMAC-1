using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuGiaoHang
{
    public string MaPhieuGiao { get; set; } = null!;

    public string MaDonHang { get; set; } = null!;

    public string MaPhieuXuat { get; set; } = null!;

    public string MaLo { get; set; } = null!;

    public string TenKh { get; set; } = null!;

    public string DiaChiGiaoHang { get; set; } = null!;

    public string MaNv { get; set; } = null!;

    public string TenNguoiGiao { get; set; } = null!;

    public byte TrangThai { get; set; }

    public string? GhiChu { get; set; }

    public DateTime NgayLap { get; set; }

    public virtual DonDatHang MaDonHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien MaNvNavigation { get; set; } = null!;

    public virtual PhieuXuatKho MaPhieuXuatNavigation { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHangChiTiet> PhieuGiaoHangChiTiets { get; set; } = new List<PhieuGiaoHangChiTiet>();
}

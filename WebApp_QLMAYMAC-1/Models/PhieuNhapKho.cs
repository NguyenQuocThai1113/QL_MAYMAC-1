using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuNhapKho
{
    public string MaPhieuNhap { get; set; } = null!;

    public string LoaiNhanPhieuNhap { get; set; } = null!;

    public DateTime ThoiGianLap { get; set; }

    public string MaLo { get; set; } = null!;

    public string MaDonDatHang { get; set; } = null!;

    public string NguoiLapPhieuId { get; set; } = null!;

    public string NguoiLapPhieu { get; set; } = null!;

    public int TongSoLuongNhap { get; set; }

    public string? GhiChu { get; set; }

    public string? MaPhieuGiaoHoanTra { get; set; }

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual DonDatHang MaDonDatHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLapPhieuNavigation { get; set; } = null!;
}

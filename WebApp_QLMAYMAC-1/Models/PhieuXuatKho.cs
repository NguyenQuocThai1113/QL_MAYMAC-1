using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuXuatKho
{
    public string MaPhieuXuat { get; set; } = null!;

    public string LoaiNhanPhieuXuat { get; set; } = null!;

    public DateTime ThoiGianLap { get; set; }

    public string MaLo { get; set; } = null!;

    public string MaDonDatHang { get; set; } = null!;

    public string NguoiLapPhieuId { get; set; } = null!;

    public string NguoiLapPhieu { get; set; } = null!;

    public int TongSoLuongXuat { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();

    public virtual DonDatHang MaDonDatHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLapPhieuNavigation { get; set; } = null!;

    public virtual PhieuGiaoHang? PhieuGiaoHang { get; set; }
}

using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuNhapKho
{
    public string MaPhieuNhap { get; set; } = null!;

    public string LoaiPhieuNhap { get; set; } = null!;

    public DateTime NgayLap { get; set; }

    public string MaLo { get; set; } = null!;

    public string MaDonHang { get; set; } = null!;

    public string NguoiLapId { get; set; } = null!;

    public virtual DonDatHang MaDonHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLap { get; set; } = null!;

    public virtual ICollection<PhieuNhapKhoChiTiet> PhieuNhapKhoChiTiets { get; set; } = new List<PhieuNhapKhoChiTiet>();
}

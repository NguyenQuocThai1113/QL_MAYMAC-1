using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuXuatKho
{
    public string MaPhieuXuat { get; set; } = null!;

    public string LoaiPhieuXuat { get; set; } = null!;

    public DateTime NgayLap { get; set; }

    public string MaLo { get; set; } = null!;

    public string MaDonHang { get; set; } = null!;

    public string NguoiLapId { get; set; } = null!;

    public virtual DonDatHang MaDonHangNavigation { get; set; } = null!;

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLap { get; set; } = null!;

    public virtual PhieuGiaoHang? PhieuGiaoHang { get; set; }

    public virtual ICollection<PhieuXuatKhoChiTiet> PhieuXuatKhoChiTiets { get; set; } = new List<PhieuXuatKhoChiTiet>();
}

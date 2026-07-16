using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class ChiTietPhieuNhap
{
    public string MaPhieuNhap { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuongNhap { get; set; }

    public virtual PhieuNhapKho MaPhieuNhapNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

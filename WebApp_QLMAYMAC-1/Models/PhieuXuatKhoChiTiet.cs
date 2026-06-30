using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuXuatKhoChiTiet
{
    public string MaPhieuXuat { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuong { get; set; }

    public virtual PhieuXuatKho MaPhieuXuatNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

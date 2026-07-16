using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class ChiTietLoSanXuat
{
    public string MaLo { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuongSanXuat { get; set; }

    public int SoLuongCanSua { get; set; }

    public DateOnly NgayBatDauMay { get; set; }

    public virtual LoSanXuat MaLoNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

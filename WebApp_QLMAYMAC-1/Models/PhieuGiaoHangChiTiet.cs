using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class PhieuGiaoHangChiTiet
{
    public string MaPhieuGiao { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuongCanGiao { get; set; }

    public int SoLuongThucTe { get; set; }

    public int? SoLuongChuaGiao { get; set; }

    public virtual PhieuGiaoHang MaPhieuGiaoNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

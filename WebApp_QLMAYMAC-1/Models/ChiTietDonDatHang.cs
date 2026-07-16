using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class ChiTietDonDatHang
{
    public string MaDonDatHang { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int TongSoLuongDat { get; set; }

    public int SoLuongDaGiao { get; set; }

    public virtual DonDatHang MaDonDatHangNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

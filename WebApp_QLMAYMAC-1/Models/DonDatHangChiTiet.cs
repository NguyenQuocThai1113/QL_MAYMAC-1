using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class DonDatHangChiTiet
{
    public string MaDonHang { get; set; } = null!;

    public string MaSpct { get; set; } = null!;

    public int SoLuongDat { get; set; }

    public int SoLuongDaGiao { get; set; }

    public int? SoLuongConLai { get; set; }

    public virtual DonDatHang MaDonHangNavigation { get; set; } = null!;

    public virtual SanPhamChiTiet MaSpctNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class KhachHang
{
    public int MaKh { get; set; }

    public string TenKh { get; set; } = null!;

    public int TongSoDonDaDat { get; set; }

    public virtual ICollection<DonDatHang> DonDatHangs { get; set; } = new List<DonDatHang>();
}

using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class DiaChiDoanhNghiep
{
    public int MaDiaChi { get; set; }

    public int MaKh { get; set; }

    public string DiaChi { get; set; } = null!;

    public virtual KhachHang MaKhNavigation { get; set; } = null!;
}

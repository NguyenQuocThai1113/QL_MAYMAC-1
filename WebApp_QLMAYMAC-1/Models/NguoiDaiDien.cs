using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class NguoiDaiDien
{
    public int MaNguoiDaiDien { get; set; }

    public int MaKh { get; set; }

    public string TenNguoiDaiDien { get; set; } = null!;

    public virtual KhachHang MaKhNavigation { get; set; } = null!;
}

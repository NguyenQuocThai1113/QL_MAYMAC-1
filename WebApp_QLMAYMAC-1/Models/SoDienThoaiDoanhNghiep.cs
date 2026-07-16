using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SoDienThoaiDoanhNghiep
{
    public int MaSoDienThoai { get; set; }

    public int MaKh { get; set; }

    public string SoDienThoai { get; set; } = null!;

    public virtual KhachHang MaKhNavigation { get; set; } = null!;
}

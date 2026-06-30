using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class TaiKhoan
{
    public string MaNhanVien { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public byte TrangThaiTaiKhoan { get; set; }

    public virtual NhanVien MaNhanVienNavigation { get; set; } = null!;
}

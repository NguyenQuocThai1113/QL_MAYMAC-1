using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class TaiKhoan
{
    public string MaNv { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public byte TrangThaiTk { get; set; }

    public virtual NhanVien MaNvNavigation { get; set; } = null!;
}

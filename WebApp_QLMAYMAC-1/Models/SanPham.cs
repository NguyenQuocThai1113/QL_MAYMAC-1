using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SanPham
{
    public string MaSanPham { get; set; } = null!;

    public string TenSanPham { get; set; } = null!;

    public int MaLoai { get; set; }

    public string DonVi { get; set; } = null!;

    public string? MoTa { get; set; }

    public byte TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime NgayCapNhat { get; set; }

    public virtual LoaiSanPham MaLoaiNavigation { get; set; } = null!;

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();

    public virtual ICollection<SanPhamFileHinhAnh> SanPhamFileHinhAnhs { get; set; } = new List<SanPhamFileHinhAnh>();

    public virtual ICollection<SanPhamFileThietKe> SanPhamFileThietKes { get; set; } = new List<SanPhamFileThietKe>();
}

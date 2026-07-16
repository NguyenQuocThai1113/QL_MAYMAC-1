using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SanPhamChiTiet
{
    public string MaSpct { get; set; } = null!;

    public string MaSp { get; set; } = null!;

    public int MaMau { get; set; }

    public int MaKichThuoc { get; set; }

    public string TenSpct { get; set; } = null!;

    public byte TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime NgayCapNhat { get; set; }

    public virtual ICollection<ChiTietDonDatHang> ChiTietDonDatHangs { get; set; } = new List<ChiTietDonDatHang>();

    public virtual ICollection<ChiTietLoSanXuat> ChiTietLoSanXuats { get; set; } = new List<ChiTietLoSanXuat>();

    public virtual ICollection<ChiTietLoTonKho> ChiTietLoTonKhos { get; set; } = new List<ChiTietLoTonKho>();

    public virtual ICollection<ChiTietPhieuGiao> ChiTietPhieuGiaos { get; set; } = new List<ChiTietPhieuGiao>();

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();

    public virtual KichThuoc MaKichThuocNavigation { get; set; } = null!;

    public virtual MauSac MaMauNavigation { get; set; } = null!;

    public virtual SanPham MaSpNavigation { get; set; } = null!;
}

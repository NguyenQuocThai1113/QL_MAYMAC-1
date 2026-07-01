using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class SanPhamChiTiet
{
    public string MaSpct { get; set; } = null!;

    public string MaSanPham { get; set; } = null!;

    public int MaMau { get; set; }

    public int MaKichThuoc { get; set; }

    public string TenSpct { get; set; } = null!;

    public byte TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime NgayCapNhat { get; set; }

    public virtual ICollection<DonDatHangChiTiet> DonDatHangChiTiets { get; set; } = new List<DonDatHangChiTiet>();

    public virtual ICollection<Kho> Khos { get; set; } = new List<Kho>();

    public virtual ICollection<LoSanXuatChiTiet> LoSanXuatChiTiets { get; set; } = new List<LoSanXuatChiTiet>();

    public virtual KichThuoc MaKichThuocNavigation { get; set; } = null!;

    public virtual MauSac MaMauNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHangChiTiet> PhieuGiaoHangChiTiets { get; set; } = new List<PhieuGiaoHangChiTiet>();

    public virtual ICollection<PhieuNhapKhoChiTiet> PhieuNhapKhoChiTiets { get; set; } = new List<PhieuNhapKhoChiTiet>();

    public virtual ICollection<PhieuXuatKhoChiTiet> PhieuXuatKhoChiTiets { get; set; } = new List<PhieuXuatKhoChiTiet>();
}

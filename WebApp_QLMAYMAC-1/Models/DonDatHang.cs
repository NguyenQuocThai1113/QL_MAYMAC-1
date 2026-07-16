using System;
using System.Collections.Generic;

namespace WebApp_QLMAYMAC_1.Models;

public partial class DonDatHang
{
    public string MaDonDatHang { get; set; } = null!;

    public int MaKh { get; set; }

    public string TenNguoiDaiDien { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string DiaChiGiaoHang { get; set; } = null!;

    public string NguoiLapDonId { get; set; } = null!;

    public string NguoiLapDon { get; set; } = null!;

    public DateTime ThoiGianTao { get; set; }

    public DateTime NgayHenGiao { get; set; }

    public int TongSoLuongDat { get; set; }

    public int TongSoLuongDaGiao { get; set; }

    public byte TrangThaiDon { get; set; }

    public virtual ICollection<ChiTietDonDatHang> ChiTietDonDatHangs { get; set; } = new List<ChiTietDonDatHang>();

    public virtual LoSanXuat? LoSanXuat { get; set; }

    public virtual KhachHang MaKhNavigation { get; set; } = null!;

    public virtual NhanVien NguoiLapDonNavigation { get; set; } = null!;

    public virtual ICollection<PhieuGiaoHang> PhieuGiaoHangs { get; set; } = new List<PhieuGiaoHang>();

    public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; } = new List<PhieuNhapKho>();

    public virtual ICollection<PhieuXuatKho> PhieuXuatKhos { get; set; } = new List<PhieuXuatKho>();
}

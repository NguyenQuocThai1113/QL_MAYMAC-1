USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLySanXuatPhanPhoi')
BEGIN
    ALTER DATABASE QuanLySanXuatPhanPhoi SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLySanXuatPhanPhoi;
END
GO

CREATE DATABASE QuanLySanXuatPhanPhoi
    COLLATE Vietnamese_100_CI_AS_SC_UTF8;
GO

USE QuanLySanXuatPhanPhoi;
GO

/*==============================================================================
  PHẦN 1: QUẢN LÝ NHÂN SỰ & TÀI KHOẢN
==============================================================================*/

CREATE TABLE BoPhan (
    MaBoPhan  INT           NOT NULL IDENTITY(1,1),
    TenBoPhan NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_BoPhan PRIMARY KEY (MaBoPhan)
);

CREATE TABLE ChucVu (
    MaChucVu  INT           NOT NULL IDENTITY(1,1),
    TenChucVu NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_ChucVu PRIMARY KEY (MaChucVu)
);

CREATE TABLE NhanVien (
    MaNhanVien       CHAR(5)       NOT NULL, 
    HoTen            NVARCHAR(100) NOT NULL,
    NgaySinh         DATE          NULL,         
    SoDienThoai      VARCHAR(15)   NULL,         
    Email            VARCHAR(150)  NULL,        
    DiaChi           NVARCHAR(300) NULL,        
    GioiTinh         TINYINT       NOT NULL DEFAULT 0, -- 0: Nam, 1: Nữ
    MaBoPhan         INT           NOT NULL,
    MaChucVu         INT           NOT NULL,
    TrangThaiLamViec TINYINT       NOT NULL DEFAULT 0, -- 0: Chưa làm, 1: Đang làm, 2: Nghỉ phép, 3: Nghỉ việc
    NgayTao          DATETIME      NOT NULL DEFAULT GETDATE(), 
    NgayCapNhat      DATETIME      NOT NULL DEFAULT GETDATE(), 

    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNhanVien),
    CONSTRAINT FK_NhanVien_BoPhan FOREIGN KEY (MaBoPhan) REFERENCES BoPhan(MaBoPhan),
    CONSTRAINT FK_NhanVien_ChucVu FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu),
    CONSTRAINT CHK_NhanVien_GioiTinh CHECK (GioiTinh IN (0, 1)),
    CONSTRAINT CHK_NhanVien_TrangThai CHECK (TrangThaiLamViec IN (0, 1, 2, 3))
);

CREATE TABLE TaiKhoan (
    MaNhanVien         CHAR(5)      NOT NULL, 
    MatKhau            VARCHAR(256) NOT NULL DEFAULT '$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2', -- Hash BCrypt: '123456'
    TrangThaiTaiKhoan  TINYINT      NOT NULL DEFAULT 0, -- 0: Khóa, 1: Hoạt động

    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaNhanVien),
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien) ON DELETE CASCADE,
    CONSTRAINT CHK_TaiKhoan_TrangThai CHECK (TrangThaiTaiKhoan IN (0, 1))
);
GO

/*==============================================================================
  PHẦN 2: QUẢN LÝ DANH MỤC & SẢN PHẨM
==============================================================================*/

CREATE TABLE LoaiSanPham (
    MaLoai    INT           NOT NULL IDENTITY(1,1),
    TenLoai   NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    TrangThai TINYINT       NOT NULL DEFAULT 0, 
    NgayTao   DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_LoaiSanPham PRIMARY KEY (MaLoai),
    CONSTRAINT CHK_LoaiSP_TrangThai CHECK (TrangThai IN (0, 1))
);

CREATE TABLE MauSac (
    MaMau     INT          NOT NULL IDENTITY(1,1),
    TenMau    NVARCHAR(50) NOT NULL, 
    TrangThai TINYINT      NOT NULL DEFAULT 0,
    CONSTRAINT PK_MauSac PRIMARY KEY (MaMau)
);

CREATE TABLE KichThuoc (
    MaKichThuoc  INT          NOT NULL IDENTITY(1,1),
    TenKichThuoc NVARCHAR(20) NOT NULL,
    TrangThai    TINYINT      NOT NULL DEFAULT 0,
    CONSTRAINT PK_KichThuoc PRIMARY KEY (MaKichThuoc)
);

CREATE TABLE SanPham (
    MaSanPham      CHAR(5)       NOT NULL, 
    TenSanPham     NVARCHAR(150) NOT NULL,
    MaLoai         INT           NOT NULL,
    DonVi          NVARCHAR(30)  NOT NULL, 
    MoTa           NVARCHAR(500) NULL,
    TrangThai      TINYINT       NOT NULL DEFAULT 0, 
    NgayTao        DATETIME      NOT NULL DEFAULT GETDATE(), 
    NgayCapNhat    DATETIME      NOT NULL DEFAULT GETDATE(), 

    CONSTRAINT PK_SanPham PRIMARY KEY (MaSanPham),
    CONSTRAINT FK_SanPham_LoaiSP FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai)
);

CREATE TABLE SanPham_FileHinhAnh (
    MaHinhAnh   INT           NOT NULL IDENTITY(1,1),
    MaSanPham   CHAR(5)       NOT NULL,
    DuongDan    NVARCHAR(500) NOT NULL,
    LaAnhChinh  BIT           NOT NULL DEFAULT 0, 
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SanPham_FileHinhAnh PRIMARY KEY (MaHinhAnh),
    CONSTRAINT FK_SPHA_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX IX_SPHA_MotAnhChinh ON SanPham_FileHinhAnh (MaSanPham) WHERE LaAnhChinh = 1;
GO

CREATE TABLE SanPham_FileThietKe (
    MaThietKe   INT           NOT NULL IDENTITY(1,1),
    MaSanPham   CHAR(5)       NOT NULL,
    TenTaiLieu  NVARCHAR(150) NOT NULL, 
    DuongDan    NVARCHAR(500) NOT NULL, 
    LoaiFile    VARCHAR(20)   NOT NULL, 
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SanPham_FileThietKe PRIMARY KEY (MaThietKe),
    CONSTRAINT FK_SPTK_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham) ON DELETE CASCADE
);
GO

CREATE TABLE SanPhamChiTiet (
    MaSPCT          CHAR(9)       NOT NULL, 
    MaSanPham       CHAR(5)       NOT NULL,
    MaMau           INT           NOT NULL,
    MaKichThuoc     INT           NOT NULL,
    TenSPCT         NVARCHAR(200) NOT NULL,
    TrangThai       TINYINT       NOT NULL DEFAULT 0,
    NgayTao         DATETIME      NOT NULL DEFAULT GETDATE(), 
    NgayCapNhat     DATETIME      NOT NULL DEFAULT GETDATE(), 

    CONSTRAINT PK_SanPhamChiTiet PRIMARY KEY (MaSPCT),
    CONSTRAINT FK_SPCT_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPCT_MauSac FOREIGN KEY (MaMau) REFERENCES MauSac(MaMau),
    CONSTRAINT FK_SPCT_KichThuoc FOREIGN KEY (MaKichThuoc) REFERENCES KichThuoc(MaKichThuoc),
    CONSTRAINT UQ_SPCT_CauHinh UNIQUE (MaSanPham, MaMau, MaKichThuoc)
);
GO

/*==============================================================================
  PHẦN 3: KHÁCH HÀNG & ĐƠN ĐẶT HÀNG
==============================================================================*/

CREATE TABLE KhachHang (
    MaKH           INT           NOT NULL IDENTITY(101,1), 
    TenKH          NVARCHAR(150) NOT NULL,
    TongSoDonDaDat INT           NOT NULL DEFAULT 0,
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH)
);

CREATE TABLE DonDatHang (
    MaDonHang         VARCHAR(15)   NOT NULL, 
    MaKH              INT           NOT NULL,
    TenKH             NVARCHAR(150) NOT NULL,
    ThoiGianDat       DATETIME      NOT NULL DEFAULT GETDATE(),
    DiaChiGiaoHang    NVARCHAR(250) NOT NULL,
    NguoiLapDonId     CHAR(5)       NOT NULL,
    NguoiLapDon       NVARCHAR(100) NOT NULL,
    NgayHenGiao       DATETIME      NOT NULL, 
    TongSoLuongDat    INT           NOT NULL DEFAULT 0,
    TongSoLuongDaGiao INT           NOT NULL DEFAULT 0,
    TrangThai         TINYINT       NOT NULL DEFAULT 0, 

    CONSTRAINT PK_DonDatHang PRIMARY KEY (MaDonHang),
    CONSTRAINT FK_DDH_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_DDH_NhanVien FOREIGN KEY (NguoiLapDonId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_DDH_TrangThai CHECK (TrangThai IN (0,1,2,3,4,5,6))
);

CREATE TABLE DonDatHang_ChiTiet (
    MaDonHang      VARCHAR(15) NOT NULL,
    MaSPCT         CHAR(9)     NOT NULL,
    SoLuongDat     INT         NOT NULL,
    SoLuongDaGiao  INT         NOT NULL DEFAULT 0,
    SoLuongConLai  AS (CASE WHEN SoLuongDat > SoLuongDaGiao THEN SoLuongDat - SoLuongDaGiao ELSE 0 END),

    CONSTRAINT PK_DonDatHang_ChiTiet PRIMARY KEY (MaDonHang, MaSPCT),
    CONSTRAINT FK_DDHCT_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonDatHang(MaDonHang) ON DELETE CASCADE,
    CONSTRAINT FK_DDHCT_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT),
    CONSTRAINT CHK_DDHCT_SL CHECK (SoLuongDat > 0)
);
GO

/*==============================================================================
  PHẦN 4: LÕI QUẢN LÝ SẢN XUẤT
==============================================================================*/

CREATE TABLE LoSanXuat (
    MaLo              VARCHAR(15)   NOT NULL, 
    MaDonHang         VARCHAR(15)   NOT NULL, 
    NgayTaoLo         DATETIME      NOT NULL DEFAULT GETDATE(),
    NguoiTaoLoId      CHAR(5)       NOT NULL, 
    TrangThaiSanXuat  TINYINT       NOT NULL DEFAULT 0, 
    TrangThaiKiemDinh TINYINT       NOT NULL DEFAULT 0, 

    CONSTRAINT PK_LoSanXuat PRIMARY KEY (MaLo),
    CONSTRAINT UQ_LoSX_MaDonHang UNIQUE (MaDonHang),
    CONSTRAINT FK_LoSX_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonDatHang(MaDonHang),
    CONSTRAINT FK_LoSX_NhanVien FOREIGN KEY (NguoiTaoLoId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_LoSX_TTSX CHECK (TrangThaiSanXuat IN (0, 1, 2)),
    CONSTRAINT CHK_LoSX_TTKD CHECK (TrangThaiKiemDinh IN (0, 1, 2, 3))
);

CREATE TABLE LoSanXuat_ChiTiet (
    MaChiTietLo    INT          NOT NULL IDENTITY(1,1),
    MaLo           VARCHAR(15)  NOT NULL, 
    MaSPCT         CHAR(9)      NOT NULL,
    SoLuongSanXuat INT          NOT NULL,
    NgayBatDauMay  DATE         NOT NULL,

    CONSTRAINT PK_LoSanXuat_ChiTiet PRIMARY KEY (MaChiTietLo),
    CONSTRAINT FK_LSXCT_LoSanXuat FOREIGN KEY (MaLo) REFERENCES LoSanXuat(MaLo) ON DELETE CASCADE,
    CONSTRAINT FK_LSXCT_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT),
    CONSTRAINT UQ_LSXCT_CauHinh UNIQUE (MaLo, MaSPCT),
    CONSTRAINT CHK_LSXCT_SoLuong CHECK (SoLuongSanXuat > 0)
);
GO

/*==============================================================================
  PHẦN 5: QUẢN LÝ KHO & CHỨNG TỪ
==============================================================================*/

CREATE TABLE Kho (
    MaLo                VARCHAR(15) NOT NULL,
    MaSPCT              CHAR(9)     NOT NULL,
    SoLuongChuaKiemDinh INT         NOT NULL DEFAULT 0,
    SoLuongQCDat        INT         NOT NULL DEFAULT 0, 
    SoLuongQCLoi        INT         NOT NULL DEFAULT 0, 
    SoLuongNhapKho      INT         NOT NULL DEFAULT 0,
    SoLuongXuatKho      INT         NOT NULL DEFAULT 0,
    TrangThaiKho        TINYINT     NOT NULL DEFAULT 0, 
    TrangThaiKiemDinh   TINYINT     NOT NULL DEFAULT 0, 

    CONSTRAINT PK_Kho PRIMARY KEY (MaLo, MaSPCT),
    CONSTRAINT FK_Kho_LoSanXuat FOREIGN KEY (MaLo) REFERENCES LoSanXuat(MaLo) ON DELETE CASCADE,
    CONSTRAINT FK_Kho_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT),
    CONSTRAINT CHK_Kho_TrangThaiKho CHECK (TrangThaiKho IN (0, 1, 2)),
    CONSTRAINT CHK_Kho_TrangThaiKiemDinh CHECK (TrangThaiKiemDinh IN (0, 1, 2, 3))
);

CREATE TABLE PhieuNhapKho (
    MaPhieuNhap   VARCHAR(15)   NOT NULL, 
    LoaiPhieuNhap NVARCHAR(100) NOT NULL, 
    NgayLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    MaLo          VARCHAR(15)   NOT NULL,
    MaDonHang     VARCHAR(15)   NOT NULL,
    NguoiLapId    CHAR(5)       NOT NULL,

    CONSTRAINT PK_PhieuNhapKho PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT FK_PNK_LoSanXuat FOREIGN KEY (MaLo) REFERENCES LoSanXuat(MaLo),
    CONSTRAINT FK_PNK_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonDatHang(MaDonHang),
    CONSTRAINT FK_PNK_NhanVien FOREIGN KEY (NguoiLapId) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE PhieuNhapKho_ChiTiet (
    MaPhieuNhap VARCHAR(15) NOT NULL,
    MaSPCT      CHAR(9)     NOT NULL,
    SoLuong     INT         NOT NULL,
    
    CONSTRAINT PK_PhieuNhapKho_ChiTiet PRIMARY KEY (MaPhieuNhap, MaSPCT),
    CONSTRAINT FK_PNKCT_Phieu FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhapKho(MaPhieuNhap) ON DELETE CASCADE,
    CONSTRAINT FK_PNKCT_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT),
    CONSTRAINT CHK_PNKCT_SL CHECK (SoLuong > 0)
);

CREATE TABLE PhieuXuatKho (
    MaPhieuXuat   VARCHAR(15)   NOT NULL, 
    LoaiPhieuXuat NVARCHAR(100) NOT NULL, 
    NgayLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    MaLo          VARCHAR(15)   NOT NULL,
    MaDonHang     VARCHAR(15)   NOT NULL,
    NguoiLapId    CHAR(5)       NOT NULL,

    CONSTRAINT PK_PhieuXuatKho PRIMARY KEY (MaPhieuXuat),
    CONSTRAINT FK_PXK_LoSanXuat FOREIGN KEY (MaLo) REFERENCES LoSanXuat(MaLo),
    CONSTRAINT FK_PXK_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonDatHang(MaDonHang),
    CONSTRAINT FK_PXK_NhanVien FOREIGN KEY (NguoiLapId) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE PhieuXuatKho_ChiTiet (
    MaPhieuXuat VARCHAR(15) NOT NULL,
    MaSPCT      CHAR(9)     NOT NULL,
    SoLuong     INT         NOT NULL,
    
    CONSTRAINT PK_PhieuXuatKho_ChiTiet PRIMARY KEY (MaPhieuXuat, MaSPCT),
    CONSTRAINT FK_PXKCT_Phieu FOREIGN KEY (MaPhieuXuat) REFERENCES PhieuXuatKho(MaPhieuXuat) ON DELETE CASCADE,
    CONSTRAINT FK_PXKCT_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT),
    CONSTRAINT CHK_PXKCT_SL CHECK (SoLuong > 0)
);
GO

/*==============================================================================
  PHẦN 6: QUẢN LÝ ĐIỀU VẬN GIAO HÀNG
==============================================================================*/

CREATE TABLE PhieuGiaoHang (
    MaPhieuGiao    VARCHAR(15)   NOT NULL, 
    MaDonHang      VARCHAR(15)   NOT NULL,
    MaPhieuXuat    VARCHAR(15)   NOT NULL, 
    MaLo           VARCHAR(15)   NOT NULL,
    TenKH          NVARCHAR(150) NOT NULL,
    DiaChiGiaoHang NVARCHAR(250) NOT NULL,
    MaNV           CHAR(5)       NOT NULL,
    TenNguoiGiao   NVARCHAR(100) NOT NULL,
    TrangThai      TINYINT       NOT NULL DEFAULT 0, 
    GhiChu         NVARCHAR(300) NULL,
    NgayLap        DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_PhieuGiaoHang PRIMARY KEY (MaPhieuGiao),
    CONSTRAINT UQ_PGH_PhieuXuat UNIQUE (MaPhieuXuat),
    CONSTRAINT FK_PGH_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonDatHang(MaDonHang),
    CONSTRAINT FK_PGH_PhieuXuat FOREIGN KEY (MaPhieuXuat) REFERENCES PhieuXuatKho(MaPhieuXuat),
    CONSTRAINT FK_PGH_LoSX FOREIGN KEY (MaLo) REFERENCES LoSanXuat(MaLo),
    CONSTRAINT FK_PGH_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_PGH_TrangThai CHECK (TrangThai IN (0,1,2,3,4))
);

CREATE TABLE PhieuGiaoHang_ChiTiet (
    MaPhieuGiao     VARCHAR(15) NOT NULL,
    MaSPCT          CHAR(9)     NOT NULL,
    SoLuongCanGiao  INT         NOT NULL,
    SoLuongThucTe   INT         NOT NULL DEFAULT 0,
    SoLuongChuaGiao AS (SoLuongCanGiao - SoLuongThucTe),

    CONSTRAINT PK_PhieuGiaoHang_ChiTiet PRIMARY KEY (MaPhieuGiao, MaSPCT),
    CONSTRAINT FK_PGHCT_PhieuGiao FOREIGN KEY (MaPhieuGiao) REFERENCES PhieuGiaoHang(MaPhieuGiao) ON DELETE CASCADE,
    CONSTRAINT FK_PGHCT_SPCT FOREIGN KEY (MaSPCT) REFERENCES SanPhamChiTiet(MaSPCT)
);
GO

/*==============================================================================
  PHẦN 7: HỆ THỐNG TRIGGER KIỂM SOÁT NGHIỆP VỤ & BẢO VỆ DỮ LIỆU
==============================================================================*/

CREATE TRIGGER TR_LoSanXuat_CamXoaLoDaChot ON LoSanXuat FOR DELETE AS
BEGIN 
    SET NOCOUNT ON; 
    IF EXISTS (SELECT 1 FROM deleted WHERE TrangThaiKiemDinh = 3) 
    BEGIN 
        RAISERROR(N'[TR-16] CẤM XÓA: Lô hàng đã đạt chuẩn QC, không được xóa!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END 
END;
GO

CREATE TRIGGER TR_LoSanXuat_BaoVeMasterHeader ON LoSanXuat AFTER UPDATE AS
BEGIN 
    SET NOCOUNT ON; 
    IF EXISTS (
        SELECT 1 FROM deleted d JOIN inserted i ON d.MaLo = i.MaLo 
        WHERE d.TrangThaiKiemDinh = 3 AND (UPDATE(NgayTaoLo) OR UPDATE(NguoiTaoLoId) OR UPDATE(MaDonHang))
    ) 
    BEGIN 
        RAISERROR(N'[TR-15] CẤM THAY ĐỔI: Lô hàng đã đạt chuẩn QC, không được sửa đổi thông tin gốc!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END 
END;
GO

CREATE TRIGGER TR_LoSanXuat_ChiTiet_BaoVeLoDaChot ON LoSanXuat_ChiTiet AFTER UPDATE AS
BEGIN 
    SET NOCOUNT ON; 
    IF EXISTS (
        SELECT 1 FROM deleted d JOIN inserted i ON d.MaChiTietLo = i.MaChiTietLo 
        JOIN LoSanXuat lsx ON i.MaLo = lsx.MaLo 
        WHERE lsx.TrangThaiKiemDinh = 3 AND (UPDATE(MaSPCT) OR UPDATE(SoLuongSanXuat))
    ) 
    BEGIN 
        RAISERROR(N'[TR-14] CẤM THAY ĐỔI: Lô hàng đã chốt QC, không cho phép sửa cấu hình chi tiết!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END 
END;
GO

CREATE TRIGGER TR_LoaiSanPham_SoftDelete ON LoaiSanPham INSTEAD OF DELETE AS 
BEGIN 
    SET NOCOUNT ON; 
    UPDATE LoaiSanPham SET TrangThai = 0 WHERE MaLoai IN (SELECT MaLoai FROM deleted); 
END;
GO

CREATE TRIGGER TR_NhanVien_ValidateDelete ON NhanVien INSTEAD OF DELETE AS 
BEGIN 
    SET NOCOUNT ON; 
    IF EXISTS (
        SELECT 1 FROM deleted d 
        JOIN TaiKhoan tk ON d.MaNhanVien = tk.MaNhanVien
        WHERE d.TrangThaiLamViec <> 3 OR tk.TrangThaiTaiKhoan <> 0
    ) 
    BEGIN 
        RAISERROR(N'[TR-02] TỪ CHỐI XÓA: Nhân viên phải được khóa tài khoản (0) và chuyển sang Đã nghỉ việc (3) trước!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END 

    DELETE FROM NhanVien WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
END;
GO

CREATE TRIGGER TR_TaiKhoan_BaoVeAdminCuoi ON TaiKhoan AFTER UPDATE AS 
BEGIN 
    SET NOCOUNT ON; 
    IF NOT UPDATE(TrangThaiTaiKhoan) RETURN; 
    DECLARE @MaChucVuGiamDoc INT; 
    SELECT @MaChucVuGiamDoc = MaChucVu FROM ChucVu WHERE TenChucVu = N'Giám đốc'; 
    IF @MaChucVuGiamDoc IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM TaiKhoan tk JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
        WHERE nv.MaChucVu = @MaChucVuGiamDoc AND tk.TrangThaiTaiKhoan = 1
    ) 
    BEGIN 
        RAISERROR(N'[TR-03] LỖI AN NINH: Không được khóa tài khoản đặc quyền Giám đốc hoạt động cuối cùng!', 16, 1); 
        ROLLBACK TRANSACTION; 
    END 
END;
GO

CREATE TRIGGER TR_DonDatHang_CountKhachHang ON DonDatHang AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE kh SET kh.TongSoDonDaDat = kh.TongSoDonDaDat + 1
    FROM KhachHang kh JOIN inserted i ON kh.MaKH = i.MaKH;
END;
GO

CREATE TRIGGER TR_LoSanXuat_AutoSyncDonHang ON LoSanXuat AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ddh SET ddh.TrangThai = 2 
    FROM DonDatHang ddh JOIN inserted i ON ddh.MaDonHang = i.MaDonHang WHERE ddh.TrangThai = 1; 
END;
GO

CREATE TRIGGER TR_LoSanXuat_ChiTiet_InitKho ON LoSanXuat_ChiTiet AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Kho (MaLo, MaSPCT, SoLuongChuaKiemDinh, SoLuongQCDat, SoLuongQCLoi, SoLuongNhapKho, SoLuongXuatKho, TrangThaiKho, TrangThaiKiemDinh)
    SELECT i.MaLo, i.MaSPCT, i.SoLuongSanXuat, 0, 0, 0, 0, 0, 0 FROM inserted i;
END;
GO

-- Xử lý Nhập kho chuẩn Set-Based (Dùng CTE gom nhóm Batch)
CREATE TRIGGER TR_PhieuNhapKho_XuLy ON PhieuNhapKho_ChiTiet AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    WITH CTE_TongNhapBatch AS (
        SELECT p.MaLo, i.MaSPCT, SUM(i.SoLuong) AS TongSL
        FROM inserted i JOIN PhieuNhapKho p ON i.MaPhieuNhap = p.MaPhieuNhap
        GROUP BY p.MaLo, i.MaSPCT
    )
    UPDATE k
    SET k.SoLuongNhapKho = k.SoLuongNhapKho + cte.TongSL
    FROM Kho k JOIN CTE_TongNhapBatch cte ON k.MaLo = cte.MaLo AND k.MaSPCT = cte.MaSPCT;

    UPDATE k
    SET k.TrangThaiKho = CASE WHEN k.SoLuongNhapKho >= lsxct.SoLuongSanXuat THEN 2 ELSE 1 END
    FROM Kho k 
    JOIN LoSanXuat_ChiTiet lsxct ON k.MaLo = lsxct.MaLo AND k.MaSPCT = lsxct.MaSPCT
    WHERE EXISTS (
        SELECT 1 FROM inserted i JOIN PhieuNhapKho p ON i.MaPhieuNhap = p.MaPhieuNhap 
        WHERE p.MaLo = k.MaLo AND i.MaSPCT = k.MaSPCT
    );

    IF EXISTS (SELECT 1 FROM PhieuNhapKho p JOIN inserted i ON p.MaPhieuNhap = i.MaPhieuNhap WHERE p.LoaiPhieuNhap = N'Nhập kho hàng bị hoàn trả')
    BEGIN
        UPDATE ddh SET ddh.TrangThai = 3
        FROM DonDatHang ddh JOIN PhieuNhapKho p ON ddh.MaDonHang = p.MaDonHang JOIN inserted i ON p.MaPhieuNhap = i.MaPhieuNhap
        WHERE p.LoaiPhieuNhap = N'Nhập kho hàng bị hoàn trả' AND ddh.TrangThai = 4;
    END
END;
GO

-- Xử lý Xuất kho chuẩn Set-Based (Chống bẫy trùng phiếu trong Batch)
CREATE TRIGGER TR_PhieuXuatKho_XuLy ON PhieuXuatKho_ChiTiet AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    WITH CTE_XuatSuaLoi AS (
        SELECT p.MaLo, i.MaSPCT, SUM(i.SoLuong) AS TongSL
        FROM inserted i JOIN PhieuXuatKho p ON i.MaPhieuXuat = p.MaPhieuXuat
        WHERE p.LoaiPhieuXuat = N'Xuất kho sửa lỗi'
        GROUP BY p.MaLo, i.MaSPCT
    )
    UPDATE k
    SET k.SoLuongQCLoi = k.SoLuongQCLoi - cte.TongSL
    FROM Kho k JOIN CTE_XuatSuaLoi cte ON k.MaLo = cte.MaLo AND k.MaSPCT = cte.MaSPCT;

    WITH CTE_XuatBan AS (
        SELECT p.MaLo, i.MaSPCT, SUM(i.SoLuong) AS TongSL
        FROM inserted i JOIN PhieuXuatKho p ON i.MaPhieuXuat = p.MaPhieuXuat
        WHERE p.LoaiPhieuXuat <> N'Xuất kho sửa lỗi'
        GROUP BY p.MaLo, i.MaSPCT
    )
    UPDATE k
    SET k.SoLuongXuatKho = k.SoLuongXuatKho + cte.TongSL
    FROM Kho k JOIN CTE_XuatBan cte ON k.MaLo = cte.MaLo AND k.MaSPCT = cte.MaSPCT;

    IF EXISTS (
        SELECT 1 FROM Kho k 
        JOIN inserted i ON k.MaSPCT = i.MaSPCT 
        JOIN PhieuXuatKho p ON i.MaPhieuXuat = p.MaPhieuXuat
        WHERE k.MaLo = p.MaLo 
          AND p.LoaiPhieuXuat <> N'Xuất kho sửa lỗi'
          AND (k.SoLuongNhapKho - k.SoLuongXuatKho < 0)
    )
    BEGIN
        RAISERROR(N'[TR-10B] TỪ CHỐI XUẤT: Số lượng xuất bán vượt quá tồn kho thực tế trên kệ!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END
END;
GO

-- ĐÃ FIX BỞI AI: Đồng bộ chính xác Đơn Hàng cho cả trạng thái Giao một phần (2) và Hoàn tất (3)
CREATE TRIGGER TR_PhieuGiaoHang_MasterUpdate ON PhieuGiaoHang AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE TrangThai = 1)
    BEGIN
        UPDATE DonDatHang
        SET TrangThai = 4
        WHERE MaDonHang IN (SELECT MaDonHang FROM inserted WHERE TrangThai = 1)
          AND TrangThai < 4;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE TrangThai IN (2, 3))
    BEGIN
        UPDATE ddct
        SET 
            ddct.SoLuongDaGiao = ISNULL((
                SELECT SUM(pghct.SoLuongThucTe)
                FROM PhieuGiaoHang pgh
                JOIN PhieuGiaoHang_ChiTiet pghct ON pgh.MaPhieuGiao = pghct.MaPhieuGiao
                WHERE pgh.MaDonHang = ddct.MaDonHang 
                  AND pghct.MaSPCT = ddct.MaSPCT 
                  AND pgh.TrangThai IN (2, 3) 
            ), 0)
        FROM DonDatHang_ChiTiet ddct
        JOIN inserted i ON ddct.MaDonHang = i.MaDonHang
        WHERE i.TrangThai IN (2, 3);

        UPDATE dh
        SET dh.TongSoLuongDaGiao = ISNULL((
            SELECT SUM(SoLuongDaGiao) 
            FROM DonDatHang_ChiTiet 
            WHERE MaDonHang = dh.MaDonHang
        ), 0)
        FROM DonDatHang dh
        JOIN inserted i ON dh.MaDonHang = i.MaDonHang
        WHERE i.TrangThai IN (2, 3);

        UPDATE dh
        SET dh.TrangThai = 5
        FROM DonDatHang dh
        JOIN inserted i ON dh.MaDonHang = i.MaDonHang
        WHERE i.TrangThai IN (2, 3)
          AND NOT EXISTS (
              SELECT 1 FROM DonDatHang_ChiTiet ddct 
              WHERE ddct.MaDonHang = dh.MaDonHang 
                AND ddct.SoLuongConLai > 0 
          );
    END
END;
GO

CREATE TRIGGER TR_Kho_AutoChotLo ON Kho AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThaiKho) AND NOT UPDATE(TrangThaiKiemDinh) RETURN;

    DECLARE @LoCandidate TABLE (MaLo VARCHAR(15));
    INSERT INTO @LoCandidate SELECT DISTINCT MaLo FROM inserted;

    UPDATE ddh
    SET ddh.TrangThai = 3
    FROM DonDatHang ddh
    JOIN LoSanXuat lsx ON ddh.MaDonHang = lsx.MaDonHang
    JOIN @LoCandidate c ON lsx.MaLo = c.MaLo
    WHERE ddh.TrangThai = 2 
      AND NOT EXISTS (
          SELECT 1 FROM Kho k 
          WHERE k.MaLo = lsx.MaLo 
            AND (k.TrangThaiKho <> 2 OR k.TrangThaiKiemDinh <> 3)
      );
END;
GO

CREATE TRIGGER TR_PhieuXuatKho_SafeDelete ON PhieuXuatKho INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM deleted d
        JOIN PhieuGiaoHang pgh ON d.MaPhieuXuat = pgh.MaPhieuXuat
        WHERE pgh.TrangThai > 0
    )
    BEGIN
        RAISERROR(N'[TR-04.1] TỪ CHỐI HỦY: Phiếu xuất kho này đã gắn với Phiếu giao đang thực thi hoặc hoàn tất!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END

    UPDATE k
    SET k.SoLuongXuatKho = k.SoLuongXuatKho - ct.SoLuong
    FROM Kho k
    JOIN deleted d ON k.MaLo = d.MaLo
    JOIN PhieuXuatKho_ChiTiet ct ON d.MaPhieuXuat = ct.MaPhieuXuat
    WHERE k.MaSPCT = ct.MaSPCT;

    DELETE FROM PhieuGiaoHang WHERE MaPhieuXuat IN (SELECT MaPhieuXuat FROM deleted);
    DELETE FROM PhieuXuatKho WHERE MaPhieuXuat IN (SELECT MaPhieuXuat FROM deleted);
END;
GO

CREATE TRIGGER TR_KhachHang_CamXoaKhiCoDon ON KhachHang INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted d JOIN DonDatHang ddh ON d.MaKH = ddh.MaKH)
    BEGIN
        RAISERROR(N'[TR-05] CẤM XÓA: Khách hàng này đã phát sinh lịch sử Đơn đặt hàng!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END
    DELETE FROM KhachHang WHERE MaKH IN (SELECT MaKH FROM deleted);
END;
GO

CREATE TRIGGER TR_DonDatHang_CamHuySaiLuc ON DonDatHang AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThai) RETURN;
    IF EXISTS (
        SELECT 1 FROM deleted d JOIN inserted i ON d.MaDonHang = i.MaDonHang
        WHERE i.TrangThai = 6 AND d.TrangThai <> 0
    )
    BEGIN
        RAISERROR(N'[TR-06] TỪ CHỐI HỦY: Chỉ được phép hủy Đơn đặt hàng khi đang ở trạng thái 0 (Chưa duyệt)!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END
END;
GO

/*==============================================================================
  PHẦN 8: DỮ LIỆU MẪU CHUẨN SEEDING
==============================================================================*/

INSERT INTO BoPhan (TenBoPhan) VALUES (N'Ban Giám đốc'), (N'Bán hàng'), (N'Sản xuất'), (N'Kiểm định Chất lượng'), (N'Kho'), (N'Giao hàng'), (N'Chưa phân công');
INSERT INTO ChucVu (TenChucVu) VALUES (N'Giám đốc'), (N'Quản lý'), (N'Nhân viên'), (N'Chưa phân công');

INSERT INTO NhanVien (MaNhanVien, HoTen, GioiTinh, MaBoPhan, MaChucVu, TrangThaiLamViec) VALUES
('NV001', N'Giám đốc Admin',        0, 1, 1, 1), 
('NV002', N'Nguyễn Văn Bán',        0, 2, 2, 1), 
('NV003', N'Trần Thị Sản Xuất',     1, 3, 2, 1), 
('NV004', N'Lê Văn Chất Lượng',     0, 4, 2, 1),
('NV005', N'Phạm Thị Kho',          1, 5, 2, 1),
('NV006', N'Hoàng Văn Điều Vận',    0, 6, 2, 1),
('NV007', N'Nguyễn Văn Tài',        0, 6, 3, 1),
('NV008', N'Trần Văn Xế',           0, 6, 3, 1),
('NV009', N'Bùi Văn Chạy',          0, 6, 3, 1),
('NV999', N'[Tài xế thuê ngoài]',   0, 6, 3, 1);

INSERT INTO TaiKhoan (MaNhanVien, TrangThaiTaiKhoan) VALUES 
('NV001', 1), ('NV002', 1), ('NV003', 1), ('NV004', 1), ('NV005', 1), ('NV006', 1), ('NV007', 0), ('NV008', 0), ('NV009', 0), ('NV999', 0);

INSERT INTO LoaiSanPham (TenLoai, MoTa, TrangThai) VALUES 
(N'Áo',   N'Các loại áo nam nữ thời trang', 1),
(N'Quần', N'Quần dài, quần tây, quần jean', 1),
(N'Đầm',  N'Đầm liền, váy công sở nữ',      1);

INSERT INTO MauSac (TenMau, TrangThai) VALUES 
(N'Trắng', 1), (N'Đen', 1), (N'Xanh Navy', 1), (N'Xanh Dương', 1), (N'Đỏ Đô', 1), 
(N'Vàng Be', 1), (N'Xám Chuột', 1), (N'Hồng Pastel', 1), (N'Xanh Rêu', 1), (N'Kẻ Sọc Trắng Đen', 1);

INSERT INTO KichThuoc (TenKichThuoc, TrangThai) VALUES 
(N'S',1),(N'M',1),(N'L',1),(N'XL',1),(N'XXL',1),(N'XXXL',1),
(N'20',1),(N'21',1),(N'22',1),(N'23',1),(N'24',1),(N'25',1),(N'26',1),(N'27',1),(N'28',1),(N'29',1),(N'30',1);

INSERT INTO SanPham (MaSanPham, TenSanPham, MaLoai, DonVi, MoTa, TrangThai) VALUES 
('01001', N'Áo Polo ngắn tay Nam', 1, N'Cái',   N'Áo thun cá sấu cộc',  1),
('02001', N'Quần Tây công sở Nam', 2, N'Chiếc', N'Quần âu đứng dáng',   1),
('03001', N'Đầm dáng chữ A Nữ',    3, N'Cái',   N'Đầm dạo phố công sở', 1);

INSERT INTO SanPham_FileHinhAnh (MaSanPham, DuongDan, LaAnhChinh) VALUES
('01001', N'http://ctymay.com/img/p1_main.jpg', 1), ('01001', N'http://ctymay.com/img/p1_side.jpg', 0),
('02001', N'http://ctymay.com/img/p2_1.jpg',    1),
('03001', N'http://ctymay.com/img/p3_1.jpg',    1), ('03001', N'http://ctymay.com/img/p3_2.jpg',    0);

INSERT INTO SanPham_FileThietKe (MaSanPham, TenTaiLieu, DuongDan, LoaiFile) VALUES
('01001', N'Rập DXF',  N'http://ctymay.com/rap/p1_rap.dxf',  'DXF'),
('01001', N'Spec PDF', N'http://ctymay.com/doc/p1_spec.pdf', 'PDF'),
('02001', N'Rập DXF',  N'http://ctymay.com/rap/p2_rap.dxf',  'DXF'),
('03001', N'Mẫu PDF',  N'http://ctymay.com/doc/p3_mau.pdf',  'PDF');

INSERT INTO SanPhamChiTiet (MaSPCT, MaSanPham, MaMau, MaKichThuoc, TenSPCT, TrangThai) VALUES 
('010010001', '01001', 1,  2,  N'Áo Polo ngắn tay Nam - Trắng - M',          1),
('010010002', '01001', 1,  3,  N'Áo Polo ngắn tay Nam - Trắng - L',          1),
('010010003', '01001', 2,  3,  N'Áo Polo ngắn tay Nam - Đen - L',            1),
('010010004', '01001', 3,  4,  N'Áo Polo ngắn tay Nam - Xanh Navy - XL',     1),
('020010001', '02001', 2,  15, N'Quần Tây công sở Nam - Đen - 28',           1),
('020010002', '02001', 2,  16, N'Quần Tây công sở Nam - Đen - 29',           1),
('020010003', '02001', 7,  17, N'Quần Tây công sở Nam - Xám Chuột - 30',     1),
('030010001', '03001', 5,  1,  N'Đầm dáng chữ A Nữ - Đỏ Đô - S',             1),
('030010002', '03001', 8,  2,  N'Đầm dáng chữ A Nữ - Hồng Pastel - M',       1),
('030010003', '03001', 10, 3,  N'Đầm dáng chữ A Nữ - Kẻ Sọc Trắng Đen - L',  1);

INSERT INTO KhachHang (TenKH, TongSoDonDaDat) VALUES 
(N'Công ty Thời trang Việt', 0), (N'Tập đoàn May mặc Global', 1), (N'Tổng công ty Dệt may Xuất', 0);
GO

/*==============================================================================
  PHẦN 9: CHẠY MÔ PHỎNG LUỒNG NGHIỆP VỤ TỰ ĐỘNG
==============================================================================*/

PRINT N'---> BƯỚC 1: Khách đặt mua -> Lập Đơn đặt hàng';
INSERT INTO DonDatHang (MaDonHang, MaKH, TenKH, ThoiGianDat, DiaChiGiaoHang, NguoiLapDonId, NguoiLapDon, NgayHenGiao, TongSoLuongDat, TrangThai)
VALUES ('DH-280626-001', 101, N'Công ty Thời trang Việt', '2026-06-28 08:30:00', N'KCN Tân Bình, HCM', 'NV002', N'Nguyễn Văn Bán', '2026-07-15 17:00:00', 1000, 1);

INSERT INTO DonDatHang_ChiTiet (MaDonHang, MaSPCT, SoLuongDat) VALUES 
('DH-280626-001', '010010002', 600), ('DH-280626-001', '010010003', 400);


PRINT N'---> BƯỚC 2: Quản lý SX tạo Lô theo đơn đặt hàng';
INSERT INTO LoSanXuat (MaLo, MaDonHang, NgayTaoLo, NguoiTaoLoId, TrangThaiSanXuat, TrangThaiKiemDinh)
VALUES ('LO-280626-001', 'DH-280626-001', '2026-06-28 09:15:00', 'NV003', 1, 0);

INSERT INTO LoSanXuat_ChiTiet (MaLo, MaSPCT, SoLuongSanXuat, NgayBatDauMay) VALUES 
('LO-280626-001', '010010002', 600, '2026-06-28'), ('LO-280626-001', '010010003', 400, '2026-06-28');


PRINT N'---> BƯỚC 3: May xong, QC kiểm đạt -> Nhập kho thành phẩm';
UPDATE LoSanXuat SET TrangThaiSanXuat = 2, TrangThaiKiemDinh = 3 WHERE MaLo = 'LO-280626-001';
UPDATE Kho SET SoLuongQCDat = SoLuongChuaKiemDinh, SoLuongChuaKiemDinh = 0, TrangThaiKiemDinh = 3 WHERE MaLo = 'LO-280626-001';

INSERT INTO PhieuNhapKho (MaPhieuNhap, LoaiPhieuNhap, NgayLap, MaLo, MaDonHang, NguoiLapId)
VALUES ('PN-280626-001', N'Nhập kho thành phẩm', '2026-06-28 14:00:00', 'LO-280626-001', 'DH-280626-001', 'NV005');

INSERT INTO PhieuNhapKho_ChiTiet (MaPhieuNhap, MaSPCT, SoLuong) VALUES 
('PN-280626-001', '010010002', 600), ('PN-280626-001', '010010003', 400);


-- ĐÃ FIX BỞI AI: Đổi chữ OUT thành định dạng tăng dần 001
PRINT N'---> BƯỚC 4: Lập chứng từ Xuất kho & Gán vào Phiếu giao';
INSERT INTO PhieuXuatKho (MaPhieuXuat, LoaiPhieuXuat, NgayLap, MaLo, MaDonHang, NguoiLapId)
VALUES ('PX-290626-001', N'Xuất kho giao hàng', '2026-06-29 07:00:00', 'LO-280626-001', 'DH-280626-001', 'NV005');

INSERT INTO PhieuXuatKho_ChiTiet (MaPhieuXuat, MaSPCT, SoLuong) VALUES 
('PX-290626-001', '010010002', 600), ('PX-290626-001', '010010003', 400);

INSERT INTO PhieuGiaoHang (MaPhieuGiao, MaDonHang, MaPhieuXuat, MaLo, TenKH, DiaChiGiaoHang, MaNV, TenNguoiGiao, TrangThai, NgayLap)
VALUES ('PG-290626-001', 'DH-280626-001', 'PX-290626-001', 'LO-280626-001', N'Công ty Thời trang Việt', N'KCN Tân Bình, HCM', 'NV007', N'Nguyễn Văn Tài', 0, '2026-06-29 07:30:00');


PRINT N'---> BƯỚC 5: Giao hoàn tất -> Đối chiếu Đơn đặt hàng';
UPDATE PhieuGiaoHang SET TrangThai = 1 WHERE MaPhieuGiao = 'PG-290626-001'; 
UPDATE PhieuGiaoHang_ChiTiet SET SoLuongThucTe = SoLuongCanGiao WHERE MaPhieuGiao = 'PG-290626-001';
UPDATE PhieuGiaoHang SET TrangThai = 3 WHERE MaPhieuGiao = 'PG-290626-001'; 

SELECT MaDonHang, TenKH, TongSoLuongDat, TongSoLuongDaGiao, TrangThai FROM DonDatHang;
GO
/*===================================================================================================
  HỆ THỐNG QUẢN LÝ CÔNG TY MAY - MASTER ERP DATABASE SCHEMA & BUSINESS TRIGGERS
  PHIÊN BẢN: 22-1 ADVANCED (DUNG HỢP TINH TÚY BẢN 15 + BẢN 22-1) [ĐÃ DEBUGGED]
  ĐẶC ĐIỂM: TÁCH RỜI TÀI KHOẢN, HÌNH ẢNH, FILE THIẾT KẾ - CHUẨN HÓA KẾ TOÁN KHO VẬN
===================================================================================================*/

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


/*===================================================================================================
  PHẦN 1: QUẢN LÝ TÀI KHOẢN & NHÂN VIÊN (MODULE 1 & 2)
===================================================================================================*/

CREATE TABLE BO_PHAN (
    MaBoPhan  INT           NOT NULL IDENTITY(1,1),
    TenBoPhan NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_BO_PHAN PRIMARY KEY (MaBoPhan)
);

CREATE TABLE CHUC_VU (
    MaChucVu  INT           NOT NULL IDENTITY(1,1),
    TenChucVu NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_CHUC_VU PRIMARY KEY (MaChucVu)
);

CREATE TABLE NHAN_VIEN (
    MaNV             CHAR(5)       NOT NULL,
    HoTen            NVARCHAR(100) NOT NULL,
    GioiTinh         TINYINT       NOT NULL DEFAULT 0,
    NgaySinh         DATE          NULL,
    SoDienThoai      VARCHAR(15)   NULL,
    Email            VARCHAR(150)  NULL,
    DiaChi           NVARCHAR(300) NULL,
    MaBoPhan         INT           NOT NULL,
    MaChucVu         INT           NOT NULL,
    TrangThaiLamViec TINYINT       NOT NULL DEFAULT 0,
    NgayTao          DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat      DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_NHAN_VIEN PRIMARY KEY (MaNV),
    CONSTRAINT FK_NHAN_VIEN_BO_PHAN FOREIGN KEY (MaBoPhan) REFERENCES BO_PHAN(MaBoPhan),
    CONSTRAINT FK_NHAN_VIEN_CHUC_VU FOREIGN KEY (MaChucVu) REFERENCES CHUC_VU(MaChucVu),
    CONSTRAINT CHK_NV_GioiTinh CHECK (GioiTinh IN (0, 1)),
    CONSTRAINT CHK_NV_TrangThaiLamViec CHECK (TrangThaiLamViec IN (0, 1, 2, 3))
);

CREATE TABLE TAI_KHOAN (
    MaNV        CHAR(5)      NOT NULL,
    MatKhau     VARCHAR(256) NOT NULL DEFAULT '$2a$12$2rGy5lnIfY8uIetYHf2pGuXufJqdJyZ.vuiHw4fS5q/8a5YjR5ec2', -- BCrypt: 123456
    TrangThaiTK TINYINT      NOT NULL DEFAULT 0,

    CONSTRAINT PK_TAI_KHOAN PRIMARY KEY (MaNV),
    CONSTRAINT FK_TAI_KHOAN_NHAN_VIEN FOREIGN KEY (MaNV) REFERENCES NHAN_VIEN(MaNV) ON DELETE CASCADE,
    CONSTRAINT CHK_TK_TrangThai CHECK (TrangThaiTK IN (0, 1))
);
GO

/*===================================================================================================
  PHẦN 2: QUẢN LÝ SẢN PHẨM & BIẾN THỂ SKU (MODULE 3: 3.1 -> 3.6)
===================================================================================================*/

CREATE TABLE LOAI_SAN_PHAM (
    MaLoai    VARCHAR(2)    NOT NULL,
    TenLoai   NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    TrangThai TINYINT       NOT NULL DEFAULT 0,
    NgayTao   DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_LOAI_SAN_PHAM PRIMARY KEY (MaLoai),
    CONSTRAINT CHK_LSP_TrangThai CHECK (TrangThai IN (0, 1))
);

CREATE TABLE MAU_SAC (
    MaMau     INT          NOT NULL IDENTITY(1,1),
    TenMau    NVARCHAR(50) NOT NULL,
    TrangThai TINYINT      NOT NULL DEFAULT 0,
    CONSTRAINT PK_MAU_SAC PRIMARY KEY (MaMau),
    CONSTRAINT CHK_MS_TrangThai CHECK (TrangThai IN (0, 1))
);

CREATE TABLE KICH_THUOC (
    MaKichThuoc  INT          NOT NULL IDENTITY(1,1),
    TenKichThuoc NVARCHAR(20) NOT NULL,
    TrangThai    TINYINT      NOT NULL DEFAULT 0,
    CONSTRAINT PK_KICH_THUOC PRIMARY KEY (MaKichThuoc),
    CONSTRAINT CHK_KT_TrangThai CHECK (TrangThai IN (0, 1))
);

CREATE TABLE SAN_PHAM (
    MaSP        CHAR(5)       NOT NULL,
    TenSP       NVARCHAR(150) NOT NULL,
    MaLoai      VARCHAR(2)    NOT NULL,
    DonVi       NVARCHAR(30)  NOT NULL,
    MoTa        NVARCHAR(500) NULL,
    TrangThai   TINYINT       NOT NULL DEFAULT 0,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SAN_PHAM PRIMARY KEY (MaSP),
    CONSTRAINT FK_SAN_PHAM_LOAI_SP FOREIGN KEY (MaLoai) REFERENCES LOAI_SAN_PHAM(MaLoai),
    CONSTRAINT CHK_SP_TrangThai CHECK (TrangThai IN (0, 1))
);

CREATE TABLE SAN_PHAM_HINH_ANH (
    MaHinhAnh  INT           NOT NULL IDENTITY(1,1),
    MaSP       CHAR(5)       NOT NULL,
    DuongDan   NVARCHAR(500) NOT NULL,
    LaAnhChinh BIT           NOT NULL DEFAULT 0,
    NgayTao    DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SAN_PHAM_HINH_ANH PRIMARY KEY (MaHinhAnh),
    CONSTRAINT FK_SPHA_SAN_PHAM FOREIGN KEY (MaSP) REFERENCES SAN_PHAM(MaSP) ON DELETE CASCADE
);
GO
CREATE UNIQUE NONCLUSTERED INDEX IX_SPHA_MotAnhChinh ON SAN_PHAM_HINH_ANH (MaSP) WHERE LaAnhChinh = 1;
GO

CREATE TABLE SAN_PHAM_FILE_THIET_KE (
    MaThietKe  INT           NOT NULL IDENTITY(1,1),
    MaSP       CHAR(5)       NOT NULL,
    TenTaiLieu NVARCHAR(150) NOT NULL,
    DuongDan   NVARCHAR(500) NOT NULL,
    LoaiFile   VARCHAR(20)   NOT NULL,
    NgayTao    DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SAN_PHAM_FILE_THIET_KE PRIMARY KEY (MaThietKe),
    CONSTRAINT FK_SPFTK_SAN_PHAM FOREIGN KEY (MaSP) REFERENCES SAN_PHAM(MaSP) ON DELETE CASCADE
);
GO

CREATE TABLE SAN_PHAM_CHI_TIET (
    MaSPCT      CHAR(9)       NOT NULL,
    MaSP        CHAR(5)       NOT NULL,
    MaMau       INT           NOT NULL,
    MaKichThuoc INT           NOT NULL,
    TenSPCT     NVARCHAR(200) NOT NULL,
    TrangThai   TINYINT       NOT NULL DEFAULT 0,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SAN_PHAM_CHI_TIET PRIMARY KEY (MaSPCT),
    CONSTRAINT FK_SPCT_SAN_PHAM FOREIGN KEY (MaSP) REFERENCES SAN_PHAM(MaSP),
    CONSTRAINT FK_SPCT_MAU_SAC FOREIGN KEY (MaMau) REFERENCES MAU_SAC(MaMau),
    CONSTRAINT FK_SPCT_KICH_THUOC FOREIGN KEY (MaKichThuoc) REFERENCES KICH_THUOC(MaKichThuoc),
    CONSTRAINT UQ_SPCT_CauHinh UNIQUE (MaSP, MaMau, MaKichThuoc),
    CONSTRAINT CHK_SPCT_TrangThai CHECK (TrangThai IN (0, 1))
);
GO

/*===================================================================================================
  PHẦN 3: QUẢN LÝ KHÁCH HÀNG & ĐƠN ĐẶT HÀNG (MODULE 5 & 6)
===================================================================================================*/

CREATE TABLE KHACH_HANG (
    MaKH           INT           NOT NULL IDENTITY(101,1),
    TenKH          NVARCHAR(150) NOT NULL,
    TongSoDonDaDat INT           NOT NULL DEFAULT 0,
    CONSTRAINT PK_KHACH_HANG PRIMARY KEY (MaKH)
);

CREATE TABLE NGUOI_DAI_DIEN (
    MaNguoiDaiDien  INT           NOT NULL IDENTITY(1,1),
    MaKH            INT           NOT NULL,
    TenNguoiDaiDien NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_NGUOI_DAI_DIEN PRIMARY KEY (MaNguoiDaiDien),
    CONSTRAINT FK_NDD_KHACH_HANG FOREIGN KEY (MaKH) REFERENCES KHACH_HANG(MaKH)
);

CREATE TABLE SO_DIEN_THOAI_DOANH_NGHIEP (
    MaSoDienThoai INT         NOT NULL IDENTITY(1,1),
    MaKH          INT         NOT NULL,
    SoDienThoai   VARCHAR(15) NOT NULL,
    CONSTRAINT PK_SO_DIEN_THOAI_DOANH_NGHIEP PRIMARY KEY (MaSoDienThoai),
    CONSTRAINT FK_SDT_KHACH_HANG FOREIGN KEY (MaKH) REFERENCES KHACH_HANG(MaKH)
);

CREATE TABLE DIA_CHI_DOANH_NGHIEP (
    MaDiaChi INT           NOT NULL IDENTITY(1,1),
    MaKH     INT           NOT NULL,
    DiaChi   NVARCHAR(300) NOT NULL,
    CONSTRAINT PK_DIA_CHI_DOANH_NGHIEP PRIMARY KEY (MaDiaChi),
    CONSTRAINT FK_DCDN_KHACH_HANG FOREIGN KEY (MaKH) REFERENCES KHACH_HANG(MaKH)
);

CREATE TABLE DON_DAT_HANG (
    MaDonDatHang      VARCHAR(15)   NOT NULL,
    MaKH              INT           NOT NULL,
    TenNguoiDaiDien   NVARCHAR(100) NOT NULL,
    SoDienThoai       VARCHAR(15)   NOT NULL,
    DiaChiGiaoHang    NVARCHAR(300) NOT NULL,
    NguoiLapDonId     CHAR(5)       NOT NULL,
    NguoiLapDon       NVARCHAR(100) NOT NULL,
    ThoiGianTao       DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayHenGiao       DATETIME      NOT NULL,
    TongSoLuongDat    INT           NOT NULL DEFAULT 0,
    TongSoLuongDaGiao INT           NOT NULL DEFAULT 0,
    TrangThaiDon      TINYINT       NOT NULL DEFAULT 0, 

    CONSTRAINT PK_DON_DAT_HANG PRIMARY KEY (MaDonDatHang),
    CONSTRAINT FK_DDH_KHACH_HANG FOREIGN KEY (MaKH) REFERENCES KHACH_HANG(MaKH),
    CONSTRAINT FK_DDH_NHAN_VIEN FOREIGN KEY (NguoiLapDonId) REFERENCES NHAN_VIEN(MaNV),
    CONSTRAINT CHK_DDH_TrangThaiDon CHECK (TrangThaiDon IN (0, 1, 2, 3, 4, 5, 6))
);

CREATE TABLE CHI_TIET_DON_DAT_HANG (
    MaDonDatHang   VARCHAR(15) NOT NULL,
    MaSPCT         CHAR(9)     NOT NULL,
    TongSoLuongDat INT         NOT NULL,
    SoLuongDaGiao  INT         NOT NULL DEFAULT 0,

    CONSTRAINT PK_CHI_TIET_DON_DAT_HANG PRIMARY KEY (MaDonDatHang, MaSPCT),
    CONSTRAINT FK_CTDDH_DON_DAT_HANG FOREIGN KEY (MaDonDatHang) REFERENCES DON_DAT_HANG(MaDonDatHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTDDH_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT),
    CONSTRAINT CHK_CTDDH_SoLuong CHECK (TongSoLuongDat > 0)
);
GO

/*===================================================================================================
  PHẦN 4: QUẢN LÝ LÔ SẢN XUẤT & TỒN KHO CHI TIẾT (MODULE 3.4 & 4)
===================================================================================================*/

CREATE TABLE LO_SAN_XUAT (
    MaLo               VARCHAR(15)   NOT NULL,
    MaDonDatHang       VARCHAR(15)   NOT NULL,
    ThoiGianTao        DATETIME      NOT NULL DEFAULT GETDATE(),
    NguoiTaoLoId       CHAR(5)       NOT NULL,
    NguoiTaoLo         NVARCHAR(100) NOT NULL,
    SoSPCT             INT           NOT NULL DEFAULT 0,
    TongSoLuongSanXuat INT           NOT NULL DEFAULT 0,
    TrangThaiSanXuat   TINYINT       NOT NULL DEFAULT 0, 
    TrangThaiKiemDinh  TINYINT       NOT NULL DEFAULT 0, 
    TrangThaiKho       TINYINT       NOT NULL DEFAULT 0, 
    TongSoLuongTonKho  INT           NOT NULL DEFAULT 0,

    CONSTRAINT PK_LO_SAN_XUAT PRIMARY KEY (MaLo),
    CONSTRAINT UQ_LSX_MaDonDatHang UNIQUE (MaDonDatHang),
    CONSTRAINT FK_LSX_DON_DAT_HANG FOREIGN KEY (MaDonDatHang) REFERENCES DON_DAT_HANG(MaDonDatHang),
    CONSTRAINT FK_LSX_NHAN_VIEN FOREIGN KEY (NguoiTaoLoId) REFERENCES NHAN_VIEN(MaNV),
    CONSTRAINT CHK_LSX_TrangThaiSanXuat CHECK (TrangThaiSanXuat IN (0, 1, 2, 3, 4)),
    CONSTRAINT CHK_LSX_TrangThaiKiemDinh CHECK (TrangThaiKiemDinh IN (0, 1, 2, 3)),
    CONSTRAINT CHK_LSX_TrangThaiKho CHECK (TrangThaiKho IN (0, 1))
);

CREATE TABLE CHI_TIET_LO_SAN_XUAT (
    MaLo           VARCHAR(15) NOT NULL,
    MaSPCT         CHAR(9)     NOT NULL,
    SoLuongSanXuat INT         NOT NULL,
    SoLuongCanSua  INT         NOT NULL DEFAULT 0,
    NgayBatDauMay  DATE        NOT NULL,

    CONSTRAINT PK_CHI_TIET_LO_SAN_XUAT PRIMARY KEY (MaLo, MaSPCT),
    CONSTRAINT FK_CTLSX_LO_SAN_XUAT FOREIGN KEY (MaLo) REFERENCES LO_SAN_XUAT(MaLo) ON DELETE CASCADE,
    CONSTRAINT FK_CTLSX_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT),
    CONSTRAINT CHK_CTLSX_SL CHECK (SoLuongSanXuat > 0)
);

CREATE TABLE CHI_TIET_LO_TON_KHO (
    MaLo                VARCHAR(15) NOT NULL,
    MaSPCT              CHAR(9)     NOT NULL,
    SoLuongSanXuat      INT         NOT NULL DEFAULT 0,
    SoLuongChuaKiemDinh INT         NOT NULL DEFAULT 0,
    SoLuongQcdat        INT         NOT NULL DEFAULT 0,
    SoLuongQcLoi        INT         NOT NULL DEFAULT 0,
    SoLuongNhapKho      INT         NOT NULL DEFAULT 0,
    SoLuongXuatKho      INT         NOT NULL DEFAULT 0,
    SoLuongTonKhoThat   AS (SoLuongNhapKho - SoLuongXuatKho),

    CONSTRAINT PK_CHI_TIET_LO_TON_KHO PRIMARY KEY (MaLo, MaSPCT),
    CONSTRAINT FK_CTLTK_LO_SAN_XUAT FOREIGN KEY (MaLo) REFERENCES LO_SAN_XUAT(MaLo) ON DELETE CASCADE,
    CONSTRAINT FK_CTLTK_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT)
);
GO

/*===================================================================================================
  PHẦN 5: CHỨNG TỪ NHẬP/XUẤT KHO & GIAO HÀNG (MODULE 4.1, 4.2 & 7)
===================================================================================================*/

CREATE TABLE PHIEU_NHAP_KHO (
    MaPhieuNhap        VARCHAR(15)   NOT NULL,
    LoaiNhanPhieuNhap  NVARCHAR(100) NOT NULL,
    ThoiGianLap        DATETIME      NOT NULL DEFAULT GETDATE(),
    MaLo               VARCHAR(15)   NOT NULL,
    MaDonDatHang       VARCHAR(15)   NOT NULL,
    NguoiLapPhieuId    CHAR(5)       NOT NULL,
    NguoiLapPhieu      NVARCHAR(100) NOT NULL,
    TongSoLuongNhap    INT           NOT NULL DEFAULT 0,
    GhiChu             NVARCHAR(500) NULL,
    MaPhieuGiaoHoanTra VARCHAR(15)   NULL,

    CONSTRAINT PK_PHIEU_NHAP_KHO PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT FK_PNK_LO_SAN_XUAT FOREIGN KEY (MaLo) REFERENCES LO_SAN_XUAT(MaLo),
    CONSTRAINT FK_PNK_DON_DAT_HANG FOREIGN KEY (MaDonDatHang) REFERENCES DON_DAT_HANG(MaDonDatHang),
    CONSTRAINT FK_PNK_NHAN_VIEN FOREIGN KEY (NguoiLapPhieuId) REFERENCES NHAN_VIEN(MaNV)
);

CREATE TABLE CHI_TIET_PHIEU_NHAP (
    MaPhieuNhap VARCHAR(15) NOT NULL,
    MaSPCT      CHAR(9)     NOT NULL,
    SoLuongNhap INT         NOT NULL,

    CONSTRAINT PK_CHI_TIET_PHIEU_NHAP PRIMARY KEY (MaPhieuNhap, MaSPCT),
    CONSTRAINT FK_CTPN_PHIEU_NHAP FOREIGN KEY (MaPhieuNhap) REFERENCES PHIEU_NHAP_KHO(MaPhieuNhap) ON DELETE CASCADE,
    CONSTRAINT FK_CTPN_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT),
    CONSTRAINT CHK_CTPN_SL CHECK (SoLuongNhap > 0)
);

CREATE TABLE PHIEU_XUAT_KHO (
    MaPhieuXuat       VARCHAR(15)   NOT NULL,
    LoaiNhanPhieuXuat NVARCHAR(100) NOT NULL,
    ThoiGianLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    MaLo              VARCHAR(15)   NOT NULL,
    MaDonDatHang      VARCHAR(15)   NOT NULL,
    NguoiLapPhieuId   CHAR(5)       NOT NULL,
    NguoiLapPhieu     NVARCHAR(100) NOT NULL,
    TongSoLuongXuat   INT           NOT NULL DEFAULT 0,
    GhiChu            NVARCHAR(500) NULL,

    CONSTRAINT PK_PHIEU_XUAT_KHO PRIMARY KEY (MaPhieuXuat),
    CONSTRAINT FK_PXK_LO_SAN_XUAT FOREIGN KEY (MaLo) REFERENCES LO_SAN_XUAT(MaLo),
    CONSTRAINT FK_PXK_DON_DAT_HANG FOREIGN KEY (MaDonDatHang) REFERENCES DON_DAT_HANG(MaDonDatHang),
    CONSTRAINT FK_PXK_NHAN_VIEN FOREIGN KEY (NguoiLapPhieuId) REFERENCES NHAN_VIEN(MaNV)
);

CREATE TABLE CHI_TIET_PHIEU_XUAT (
    MaPhieuXuat VARCHAR(15) NOT NULL,
    MaSPCT      CHAR(9)     NOT NULL,
    SoLuongXuat INT         NOT NULL,

    CONSTRAINT PK_CHI_TIET_PHIEU_XUAT PRIMARY KEY (MaPhieuXuat, MaSPCT),
    CONSTRAINT FK_CTPX_PHIEU_XUAT FOREIGN KEY (MaPhieuXuat) REFERENCES PHIEU_XUAT_KHO(MaPhieuXuat) ON DELETE CASCADE,
    CONSTRAINT FK_CTPX_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT),
    CONSTRAINT CHK_CTPX_SL CHECK (SoLuongXuat > 0)
);

CREATE TABLE PHIEU_GIAO_HANG (
    MaPhieuGiao         VARCHAR(15)   NOT NULL,
    MaDonDatHang        VARCHAR(15)   NOT NULL,
    MaPhieuXuat         VARCHAR(15)   NOT NULL,
    MaLo                VARCHAR(15)   NOT NULL,
    TenKH               NVARCHAR(150) NOT NULL,
    TenNguoiDaiDien     NVARCHAR(100) NOT NULL,
    SoDienThoai         VARCHAR(15)   NOT NULL,
    DiaChiGiaoHang      NVARCHAR(300) NOT NULL,
    NguoiLapPhieuId     CHAR(5)       NOT NULL,
    NguoiLapPhieu       NVARCHAR(100) NOT NULL,
    MaNhanVienGiaoHang  CHAR(5)       NOT NULL,
    TenNhanVienGiaoHang NVARCHAR(100) NOT NULL,
    TrangThaiGiaoHang   TINYINT       NOT NULL DEFAULT 0, 
    ThoiGianLap         DATETIME      NOT NULL DEFAULT GETDATE(),
    GhiChuChuyenDi      NVARCHAR(500) NULL,

    CONSTRAINT PK_PHIEU_GIAO_HANG PRIMARY KEY (MaPhieuGiao),
    CONSTRAINT UQ_PGH_MaPhieuXuat UNIQUE (MaPhieuXuat),
    CONSTRAINT FK_PGH_DON_DAT_HANG FOREIGN KEY (MaDonDatHang) REFERENCES DON_DAT_HANG(MaDonDatHang),
    CONSTRAINT FK_PGH_PHIEU_XUAT FOREIGN KEY (MaPhieuXuat) REFERENCES PHIEU_XUAT_KHO(MaPhieuXuat),
    CONSTRAINT FK_PGH_LO_SAN_XUAT FOREIGN KEY (MaLo) REFERENCES LO_SAN_XUAT(MaLo),
    CONSTRAINT FK_PGH_NGUOI_LAP FOREIGN KEY (NguoiLapPhieuId) REFERENCES NHAN_VIEN(MaNV),
    CONSTRAINT FK_PGH_NV_GIAO FOREIGN KEY (MaNhanVienGiaoHang) REFERENCES NHAN_VIEN(MaNV),
    CONSTRAINT CHK_PGH_TrangThaiGiao CHECK (TrangThaiGiaoHang IN (0, 1, 2, 3))
);

CREATE TABLE CHI_TIET_PHIEU_GIAO (
    MaPhieuGiao    VARCHAR(15) NOT NULL,
    MaSPCT         CHAR(9)     NOT NULL,
    SoLuongCanGiao INT         NOT NULL,
    SoLuongThucTe  INT         NOT NULL DEFAULT 0,

    CONSTRAINT PK_CHI_TIET_PHIEU_GIAO PRIMARY KEY (MaPhieuGiao, MaSPCT),
    CONSTRAINT FK_CTPG_PHIEU_GIAO FOREIGN KEY (MaPhieuGiao) REFERENCES PHIEU_GIAO_HANG(MaPhieuGiao) ON DELETE CASCADE,
    CONSTRAINT FK_CTPG_SPCT FOREIGN KEY (MaSPCT) REFERENCES SAN_PHAM_CHI_TIET(MaSPCT)
);
GO

/*===================================================================================================
  PHẦN 6: HỆ THỐNG TRIGGER NGHIỆP VỤ LÕI 
===================================================================================================*/

CREATE TRIGGER TR_NHAN_VIEN_VALIDATE_DELETE ON NHAN_VIEN INSTEAD OF DELETE AS 
BEGIN 
    SET NOCOUNT ON; 
    IF EXISTS (
        SELECT 1 FROM deleted d 
        JOIN TAI_KHOAN tk ON d.MaNV = tk.MaNV
        WHERE d.TrangThaiLamViec <> 3 OR tk.TrangThaiTK <> 0
    ) 
    BEGIN 
        RAISERROR(N'[LỖI NGHIỆP VỤ]: Nhân viên phải được khóa tài khoản (0) và chuyển sang Đã nghỉ việc (3) trước khi xóa!', 16, 1); 
        ROLLBACK TRANSACTION; RETURN; 
    END 
    DELETE FROM NHAN_VIEN WHERE MaNV IN (SELECT MaNV FROM deleted);
END;
GO

CREATE TRIGGER TR_TAI_KHOAN_BAO_VE_ADMIN_CUOI ON TAI_KHOAN AFTER UPDATE AS 
BEGIN 
    SET NOCOUNT ON; 
    IF NOT UPDATE(TrangThaiTK) RETURN; 
    DECLARE @MaChucVuAdmin INT; 
    SELECT @MaChucVuAdmin = MaChucVu FROM CHUC_VU WHERE TenChucVu = N'Admin'; 
    IF @MaChucVuAdmin IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM TAI_KHOAN tk JOIN NHAN_VIEN nv ON tk.MaNV = nv.MaNV
        WHERE nv.MaChucVu = @MaChucVuAdmin AND tk.TrangThaiTK = 1
    ) 
    BEGIN 
        RAISERROR(N'[LỖI AN NINH]: Không được khóa tài khoản đặc quyền Admin đang hoạt động cuối cùng!', 16, 1); 
        ROLLBACK TRANSACTION; 
    END 
END;
GO

CREATE TRIGGER TR_DON_DAT_HANG_AFTER_INSERT ON DON_DAT_HANG AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE kh
    SET kh.TongSoDonDaDat = kh.TongSoDonDaDat + 1
    FROM KHACH_HANG kh JOIN inserted i ON kh.MaKH = i.MaKH;
END;
GO

CREATE TRIGGER TR_DON_DAT_HANG_BEFORE_UPDATE ON DON_DAT_HANG AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThaiDon) RETURN;

    IF EXISTS (
        SELECT 1 FROM deleted d JOIN inserted i ON d.MaDonDatHang = i.MaDonDatHang
        WHERE i.TrangThaiDon = 6 AND d.TrangThaiDon <> 0
    )
    BEGIN
        RAISERROR(N'[LỖI NGHIỆP VỤ]: Chỉ được phép hủy Đơn đặt hàng khi đang ở trạng thái 0 (Chưa duyệt)!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END
END;
GO

CREATE TRIGGER TR_LO_SAN_XUAT_AFTER_INSERT ON LO_SAN_XUAT AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    UPDATE ddh
    SET ddh.TrangThaiDon = 2
    FROM DON_DAT_HANG ddh JOIN inserted i ON ddh.MaDonDatHang = i.MaDonDatHang
    WHERE ddh.TrangThaiDon = 1;

    INSERT INTO CHI_TIET_LO_SAN_XUAT (MaLo, MaSPCT, SoLuongSanXuat, SoLuongCanSua, NgayBatDauMay)
    SELECT i.MaLo, ct.MaSPCT, ct.TongSoLuongDat, 0, CAST(GETDATE() AS DATE)
    FROM inserted i JOIN CHI_TIET_DON_DAT_HANG ct ON i.MaDonDatHang = ct.MaDonDatHang;

	INSERT INTO CHI_TIET_LO_TON_KHO (MaLo, MaSPCT, SoLuongSanXuat, SoLuongChuaKiemDinh, SoLuongQcdat, SoLuongQcLoi, SoLuongNhapKho, SoLuongXuatKho)
	SELECT i.MaLo, ct.MaSPCT, ct.TongSoLuongDat, 0, 0, 0, 0, 0
	FROM inserted i JOIN CHI_TIET_DON_DAT_HANG ct ON i.MaDonDatHang = ct.MaDonDatHang;
END;
GO

CREATE TRIGGER TR_CHI_TIET_PHIEU_NHAP_AFTER_INSERT ON CHI_TIET_PHIEU_NHAP AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    ;WITH CTE_Nhap AS (
        SELECT p.MaLo, p.LoaiNhanPhieuNhap, i.MaSPCT, SUM(i.SoLuongNhap) AS TongNhap
        FROM inserted i JOIN PHIEU_NHAP_KHO p ON i.MaPhieuNhap = p.MaPhieuNhap
        GROUP BY p.MaLo, p.LoaiNhanPhieuNhap, i.MaSPCT
    )
    UPDATE kho
    SET kho.SoLuongNhapKho = kho.SoLuongNhapKho + cte.TongNhap,
        kho.SoLuongChuaKiemDinh = CASE 
            WHEN cte.LoaiNhanPhieuNhap IN (N'Nhập kho thành phẩm', N'Nhập kho sau sửa') 
            THEN kho.SoLuongChuaKiemDinh + cte.TongNhap ELSE kho.SoLuongChuaKiemDinh END
    FROM CHI_TIET_LO_TON_KHO kho JOIN CTE_Nhap cte ON kho.MaLo = cte.MaLo AND kho.MaSPCT = cte.MaSPCT;

    ;WITH CTE_NhapSua AS (
        SELECT p.MaLo, i.MaSPCT, SUM(i.SoLuongNhap) AS TongNhap
        FROM inserted i JOIN PHIEU_NHAP_KHO p ON i.MaPhieuNhap = p.MaPhieuNhap
        WHERE p.LoaiNhanPhieuNhap = N'Nhập kho sau sửa'
        GROUP BY p.MaLo, i.MaSPCT
    )
    UPDATE lsxct
    SET lsxct.SoLuongCanSua = CASE WHEN lsxct.SoLuongCanSua >= cte.TongNhap THEN lsxct.SoLuongCanSua - cte.TongNhap ELSE 0 END
    FROM CHI_TIET_LO_SAN_XUAT lsxct JOIN CTE_NhapSua cte ON lsxct.MaLo = cte.MaLo AND lsxct.MaSPCT = cte.MaSPCT;

    UPDATE lsx
    SET lsx.TrangThaiSanXuat = 4, lsx.TrangThaiKiemDinh = 0
    FROM LO_SAN_XUAT lsx
    WHERE EXISTS (
        SELECT 1 FROM inserted i JOIN PHIEU_NHAP_KHO p ON i.MaPhieuNhap = p.MaPhieuNhap
        WHERE p.MaLo = lsx.MaLo AND p.LoaiNhanPhieuNhap = N'Nhập kho sau sửa'
    );

    UPDATE lsx
    SET lsx.TongSoLuongTonKho = ISNULL((SELECT SUM(SoLuongTonKhoThat) FROM CHI_TIET_LO_TON_KHO WHERE MaLo = lsx.MaLo), 0),
        lsx.TrangThaiKho = CASE 
            WHEN NOT EXISTS (
                SELECT 1 FROM CHI_TIET_LO_TON_KHO 
                WHERE MaLo = lsx.MaLo AND SoLuongNhapKho < SoLuongSanXuat
            ) THEN 1 ELSE 0 END
    FROM LO_SAN_XUAT lsx
    WHERE EXISTS (SELECT 1 FROM inserted i JOIN PHIEU_NHAP_KHO p ON i.MaPhieuNhap = p.MaPhieuNhap WHERE p.MaLo = lsx.MaLo);
END;
GO

CREATE TRIGGER TR_CHI_TIET_PHIEU_XUAT_AFTER_INSERT ON CHI_TIET_PHIEU_XUAT AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat
        JOIN CHI_TIET_LO_TON_KHO kho ON p.MaLo = kho.MaLo AND i.MaSPCT = kho.MaSPCT
        WHERE p.LoaiNhanPhieuXuat = N'Xuất kho sửa lỗi' AND i.SoLuongXuat > kho.SoLuongQcLoi
    )
    BEGIN
        RAISERROR(N'[RÀNG BUỘC G]: Số lượng xuất sửa lỗi TUYỆT ĐỐI KHÔNG VƯỢT QUÁ Số lượng QC lỗi trong kho!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat
        JOIN CHI_TIET_LO_TON_KHO kho ON p.MaLo = kho.MaLo AND i.MaSPCT = kho.MaSPCT
        WHERE p.LoaiNhanPhieuXuat = N'Xuất kho giao hàng' AND i.SoLuongXuat > kho.SoLuongTonKhoThat
    )
    BEGIN
        RAISERROR(N'[RÀNG BUỘC M]: Số lượng xuất giao hàng không được vượt quá Tồn kho thực tế trên kệ!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END

    ;WITH CTE_Xuat AS (
        SELECT p.MaLo, p.LoaiNhanPhieuXuat, i.MaSPCT, SUM(i.SoLuongXuat) AS TongXuat
        FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat
        GROUP BY p.MaLo, p.LoaiNhanPhieuXuat, i.MaSPCT
    )
    UPDATE kho
    SET kho.SoLuongXuatKho = kho.SoLuongXuatKho + cte.TongXuat,
        kho.SoLuongQcLoi = CASE WHEN cte.LoaiNhanPhieuXuat = N'Xuất kho sửa lỗi' AND kho.SoLuongQcLoi >= cte.TongXuat 
                              THEN kho.SoLuongQcLoi - cte.TongXuat ELSE kho.SoLuongQcLoi END
    FROM CHI_TIET_LO_TON_KHO kho JOIN CTE_Xuat cte ON kho.MaLo = cte.MaLo AND kho.MaSPCT = cte.MaSPCT;

    ;WITH CTE_XuatSua AS (
        SELECT p.MaLo, i.MaSPCT, SUM(i.SoLuongXuat) AS TongXuat
        FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat
        WHERE p.LoaiNhanPhieuXuat = N'Xuất kho sửa lỗi'
        GROUP BY p.MaLo, i.MaSPCT
    )
    UPDATE lsxct
    SET lsxct.SoLuongCanSua = lsxct.SoLuongCanSua + cte.TongXuat
    FROM CHI_TIET_LO_SAN_XUAT lsxct JOIN CTE_XuatSua cte ON lsxct.MaLo = cte.MaLo AND lsxct.MaSPCT = cte.MaSPCT;

    UPDATE lsx
    SET lsx.TrangThaiKiemDinh = 2
    FROM LO_SAN_XUAT lsx
    WHERE EXISTS (
        SELECT 1 FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat
        WHERE p.MaLo = lsx.MaLo AND p.LoaiNhanPhieuXuat = N'Xuất kho sửa lỗi'
    );

    UPDATE lsx
    SET lsx.TongSoLuongTonKho = ISNULL((SELECT SUM(SoLuongTonKhoThat) FROM CHI_TIET_LO_TON_KHO WHERE MaLo = lsx.MaLo), 0)
    FROM LO_SAN_XUAT lsx
    WHERE EXISTS (SELECT 1 FROM inserted i JOIN PHIEU_XUAT_KHO p ON i.MaPhieuXuat = p.MaPhieuXuat WHERE p.MaLo = lsx.MaLo);
END;
GO

CREATE TRIGGER TR_PHIEU_XUAT_KHO_INSTEAD_OF_DELETE ON PHIEU_XUAT_KHO INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM deleted d JOIN PHIEU_GIAO_HANG pgh ON d.MaPhieuXuat = pgh.MaPhieuXuat
        WHERE pgh.TrangThaiGiaoHang > 0
    )
    BEGIN
        RAISERROR(N'[LỖI HỦY PHIẾU]: Phiếu xuất kho đã gắn với Phiếu giao đang thực thi hoặc hoàn tất, không thể hủy!', 16, 1);
        ROLLBACK TRANSACTION; RETURN;
    END

    ;WITH CTE_Del AS (
        SELECT d.MaLo, ct.MaSPCT, SUM(ct.SoLuongXuat) AS TongXuat
        FROM deleted d JOIN CHI_TIET_PHIEU_XUAT ct ON d.MaPhieuXuat = ct.MaPhieuXuat
        WHERE d.LoaiNhanPhieuXuat = N'Xuất kho giao hàng'
        GROUP BY d.MaLo, ct.MaSPCT
    )
    UPDATE kho
    SET kho.SoLuongXuatKho = kho.SoLuongXuatKho - cte.TongXuat
    FROM CHI_TIET_LO_TON_KHO kho JOIN CTE_Del cte ON kho.MaLo = cte.MaLo AND kho.MaSPCT = cte.MaSPCT;

    DELETE FROM PHIEU_GIAO_HANG WHERE MaPhieuXuat IN (SELECT MaPhieuXuat FROM deleted);
    DELETE FROM CHI_TIET_PHIEU_XUAT WHERE MaPhieuXuat IN (SELECT MaPhieuXuat FROM deleted);
    DELETE FROM PHIEU_XUAT_KHO WHERE MaPhieuXuat IN (SELECT MaPhieuXuat FROM deleted);
END;
GO

CREATE TRIGGER TR_PHIEU_GIAO_HANG_AFTER_UPDATE ON PHIEU_GIAO_HANG AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThaiGiaoHang) RETURN;

    IF EXISTS (SELECT 1 FROM inserted WHERE TrangThaiGiaoHang = 1)
    BEGIN
        UPDATE ddh
        SET ddh.TrangThaiDon = 4
        FROM DON_DAT_HANG ddh JOIN inserted i ON ddh.MaDonDatHang = i.MaDonDatHang
        WHERE ddh.TrangThaiDon < 4;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE TrangThaiGiaoHang = 2)
    BEGIN
        UPDATE ct
        SET ct.SoLuongThucTe = ct.SoLuongCanGiao
        FROM CHI_TIET_PHIEU_GIAO ct JOIN inserted i ON ct.MaPhieuGiao = i.MaPhieuGiao
        WHERE i.TrangThaiGiaoHang = 2;

        UPDATE ctddh
        SET ctddh.SoLuongDaGiao = ISNULL((
            SELECT SUM(ctpg.SoLuongThucTe)
            FROM PHIEU_GIAO_HANG pgh JOIN CHI_TIET_PHIEU_GIAO ctpg ON pgh.MaPhieuGiao = ctpg.MaPhieuGiao
            WHERE pgh.MaDonDatHang = ctddh.MaDonDatHang AND ctpg.MaSPCT = ctddh.MaSPCT AND pgh.TrangThaiGiaoHang = 2
        ), 0)
        FROM CHI_TIET_DON_DAT_HANG ctddh JOIN inserted i ON ctddh.MaDonDatHang = i.MaDonDatHang
        WHERE i.TrangThaiGiaoHang = 2;

        UPDATE ddh
        SET ddh.TongSoLuongDaGiao = ISNULL((SELECT SUM(SoLuongDaGiao) FROM CHI_TIET_DON_DAT_HANG WHERE MaDonDatHang = ddh.MaDonDatHang), 0)
        FROM DON_DAT_HANG ddh JOIN inserted i ON ddh.MaDonDatHang = i.MaDonDatHang
        WHERE i.TrangThaiGiaoHang = 2;

        UPDATE ddh
        SET ddh.TrangThaiDon = 5
        FROM DON_DAT_HANG ddh JOIN inserted i ON ddh.MaDonDatHang = i.MaDonDatHang
        WHERE i.TrangThaiGiaoHang = 2
          AND NOT EXISTS (
              SELECT 1 FROM CHI_TIET_DON_DAT_HANG ctddh 
              WHERE ctddh.MaDonDatHang = ddh.MaDonDatHang AND ctddh.SoLuongDaGiao < ctddh.TongSoLuongDat
          );
    END
END;
GO

CREATE TRIGGER TR_PHIEU_NHAP_KHO_VALIDATION ON PHIEU_NHAP_KHO AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN LO_SAN_XUAT lsx ON i.MaLo = lsx.MaLo
        WHERE i.LoaiNhanPhieuNhap = N'Nhập kho thành phẩm' 
          AND lsx.TrangThaiSanXuat <> 4
    )
    BEGIN
        RAISERROR(N'[LỖI NGHIỆP VỤ BƯỚC E]: Xưởng chưa may xong! Chỉ được lập Phiếu nhập thành phẩm khi Lô đạt trạng thái "4: Đã sản xuất xong"!', 16, 1);
        ROLLBACK TRANSACTION; 
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN LO_SAN_XUAT lsx ON i.MaLo = lsx.MaLo
        WHERE i.LoaiNhanPhieuNhap = N'Nhập kho sau sửa' 
          AND lsx.TrangThaiSanXuat <> 3
    )
    BEGIN
        RAISERROR(N'[LỖI NGHIỆP VỤ BƯỚC K]: Xưởng chưa sửa lỗi xong! Chỉ được lập Phiếu nhập sau sửa khi Lô đạt trạng thái "3: Đã sửa xong"!', 16, 1);
        ROLLBACK TRANSACTION; 
        RETURN;
    END
END;
GO

/*===================================================================================================
  PHẦN 7: HỆ THỐNG VIEW TRUY VẤN - TỔNG HỢP JOIN HOÀN HẢO
===================================================================================================*/

CREATE VIEW V_NHAN_VIEN AS
SELECT nv.MaNV, nv.HoTen, nv.GioiTinh, bp.TenBoPhan, cv.TenChucVu, nv.TrangThaiLamViec, tk.TrangThaiTK
FROM NHAN_VIEN nv
JOIN BO_PHAN bp ON nv.MaBoPhan = bp.MaBoPhan
JOIN CHUC_VU cv ON nv.MaChucVu = cv.MaChucVu
LEFT JOIN TAI_KHOAN tk ON nv.MaNV = tk.MaNV;
GO

CREATE VIEW V_SAN_PHAM AS
SELECT sp.MaSP, sp.TenSP, lsp.TenLoai, sp.DonVi, sp.MoTa, sp.TrangThai,
       ha.DuongDan AS AnhChinh,
       (SELECT STRING_AGG(DuongDan, ', ') FROM SAN_PHAM_FILE_THIET_KE WHERE MaSP = sp.MaSP) AS DanhSachFile
FROM SAN_PHAM sp 
JOIN LOAI_SAN_PHAM lsp ON sp.MaLoai = lsp.MaLoai
LEFT JOIN SAN_PHAM_HINH_ANH ha ON sp.MaSP = ha.MaSP AND ha.LaAnhChinh = 1;
GO

CREATE VIEW V_SAN_PHAM_CHI_TIET AS
SELECT spct.MaSPCT, lsp.TenLoai, sp.TenSP, spct.TenSPCT, sp.DonVi, ms.TenMau, kt.TenKichThuoc, spct.TrangThai
FROM SAN_PHAM_CHI_TIET spct
JOIN SAN_PHAM sp ON spct.MaSP = sp.MaSP
JOIN LOAI_SAN_PHAM lsp ON sp.MaLoai = lsp.MaLoai
JOIN MAU_SAC ms ON spct.MaMau = ms.MaMau
JOIN KICH_THUOC kt ON spct.MaKichThuoc = kt.MaKichThuoc;
GO

CREATE VIEW V_LO_TON_KHO_TONG AS
SELECT MaLo, MaDonDatHang, ThoiGianTao, SoSPCT, TongSoLuongSanXuat, TongSoLuongTonKho, TrangThaiKho, TrangThaiKiemDinh
FROM LO_SAN_XUAT;
GO

CREATE VIEW V_CHI_TIET_LO_TON_KHO AS
SELECT ctk.MaLo, ctk.MaSPCT, spct.TenSPCT, sp.DonVi, ctk.SoLuongSanXuat, ctk.SoLuongChuaKiemDinh, ctk.SoLuongQcdat, ctk.SoLuongQcLoi, ctk.SoLuongNhapKho, ctk.SoLuongXuatKho, ctk.SoLuongTonKhoThat
FROM CHI_TIET_LO_TON_KHO ctk
JOIN SAN_PHAM_CHI_TIET spct ON ctk.MaSPCT = spct.MaSPCT
JOIN SAN_PHAM sp ON spct.MaSP = sp.MaSP;
GO

/*===================================================================================================
  PHẦN 8: SEEDING DỮ LIỆU MẪU MỤC IV - CHUẨN XÁC TOÁN HỌC & ĐƠN VỊ TÍNH (THÍCH ỨNG CẤU TRÚC MỚI)
  [ĐÃ CẬP NHẬT ĐỂ TƯƠNG THÍCH HOÀN TOÀN VỚI HỆ THỐNG TRIGGER SET-BASED]
===================================================================================================*/

INSERT INTO BO_PHAN (TenBoPhan) VALUES 
(N'Admin'), (N'Bán hàng'), (N'Sản xuất'), (N'Kiểm định Chất lượng'), (N'Kho'), (N'Giao hàng'), (N'Chưa Phân Công');

INSERT INTO CHUC_VU (TenChucVu) VALUES 
(N'Admin'), (N'Quản lý'), (N'Nhân viên'), (N'Chưa Phân Công');

INSERT INTO NHAN_VIEN (MaNV, HoTen, GioiTinh, MaBoPhan, MaChucVu, TrangThaiLamViec) VALUES
('NV001', N'Giám đốc Admin',        0, 1, 1, 1),
('NV002', N'Nguyễn Văn Bán',        0, 2, 2, 1),
('NV003', N'Trần Thị Sản Xuất',     1, 3, 2, 1),
('NV004', N'Lê Văn Chất Lượng',     0, 4, 2, 1),
('NV005', N'Phạm Thị Kho',          1, 5, 2, 1),
('NV006', N'Hoàng Văn Điều Vận',    0, 6, 2, 1),
('NV007', N'Nguyễn Văn Tài',        0, 6, 3, 1),
('NV008', N'Trần Văn Xế',           0, 6, 3, 1),
('NV009', N'Bùi Văn Chạy',          0, 6, 3, 1);

INSERT INTO TAI_KHOAN (MaNV, TrangThaiTK) VALUES
('NV001', 1), ('NV002', 1), ('NV003', 1), ('NV004', 1), ('NV005', 1), ('NV006', 1),
('NV007', 0), ('NV008', 0), ('NV009', 0);

INSERT INTO LOAI_SAN_PHAM (MaLoai, TenLoai, MoTa, TrangThai) VALUES
('01', N'Áo',   N'Các loại áo nam nữ thời trang', 1),
('02', N'Quần', N'Quần dài, quần tây, quần jean', 1),
('03', N'Đầm',  N'Đầm liền, váy công sở nữ',      1);

INSERT INTO MAU_SAC (TenMau, TrangThai) VALUES
(N'Trắng', 1), (N'Đen', 1), (N'Xanh Navy', 1), (N'Xanh Dương', 1), (N'Đỏ Đô', 1),
(N'Vàng Be', 1), (N'Xám Chuột', 1), (N'Hồng Pastel', 1), (N'Xanh Rêu', 1), (N'Kẻ Sọc Trắng Đen', 1);

INSERT INTO KICH_THUOC (TenKichThuoc, TrangThai) VALUES
(N'S',1), (N'M',1), (N'L',1), (N'XL',1), (N'XXL',1), (N'XXXL',1),
(N'20',1), (N'21',1), (N'22',1), (N'23',1), (N'24',1), (N'25',1), (N'26',1), (N'27',1), (N'28',1), (N'29',1), (N'30',1);

INSERT INTO SAN_PHAM (MaSP, TenSP, MaLoai, DonVi, MoTa, TrangThai) VALUES
('01001', N'Áo Polo ngắn tay Nam', '01', N'Cái',   N'Áo thun cá sấu cộc',  1),
('02001', N'Quần Tây công sở Nam', '02', N'Chiếc', N'Quần âu đứng dáng',   1),
('03001', N'Đầm dáng chữ A Nữ',    '03', N'Cái',   N'Đầm dạo phố công sở', 1);

INSERT INTO SAN_PHAM_HINH_ANH (MaSP, DuongDan, LaAnhChinh) VALUES
('01001', N'http://ctymay.com/img/p1_1.jpg', 1),
('01001', N'http://ctymay.com/img/p1_2.jpg', 0),
('02001', N'http://ctymay.com/img/p2_1.jpg', 1),
('03001', N'http://ctymay.com/img/p3_1.jpg', 1),
('03001', N'http://ctymay.com/img/p3_2.jpg', 0);

INSERT INTO SAN_PHAM_FILE_THIET_KE (MaSP, TenTaiLieu, DuongDan, LoaiFile) VALUES
('01001', N'Rập may chuẩn', N'http://ctymay.com/rap/p1_rap.dxf', 'DXF'),
('01001', N'Bảng thông số',  N'http://ctymay.com/doc/p1_spec.pdf', 'PDF'),
('02001', N'Rập quần tây',  N'http://ctymay.com/rap/p2_rap.dxf', 'DXF'),
('03001', N'Tài liệu mẫu',  N'http://ctymay.com/doc/p3_mau.pdf',  'PDF');

INSERT INTO SAN_PHAM_CHI_TIET (MaSPCT, MaSP, MaMau, MaKichThuoc, TenSPCT, TrangThai) VALUES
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

INSERT INTO KHACH_HANG (TenKH, TongSoDonDaDat) VALUES
(N'Công ty Thời trang Việt', 0),
(N'Tập đoàn May mặc Global', 0),
(N'Tổng công ty Dệt may Xuất', 0);

INSERT INTO NGUOI_DAI_DIEN (MaKH, TenNguoiDaiDien) VALUES
(101, N'Trần Văn Khách'), (101, N'Lê Thị Mua'),
(102, N'John Smith'),     (102, N'Hà'),
(103, N'Hoàng Thu Thủy'), (103, N'Nam');

INSERT INTO SO_DIEN_THOAI_DOANH_NGHIEP (MaKH, SoDienThoai) VALUES
(101, '0909123456'), (101, '0918654321'),
(102, '0988777888'), (102, '0966888666'),
(103, '0933222111'), (103, '0911122233');

INSERT INTO DIA_CHI_DOANH_NGHIEP (MaKH, DiaChi) VALUES
(101, N'123 Lê Lợi, Phường Bến Thành, Quận 1, TP.HCM'),
(101, N'Kho KCN Tân Bình, Phường Tây Thạnh, Quận Tân Phú, TP.HCM'),
(102, N'Tòa nhà Lotte, 54 Liễu Giai, Ba Đình, Hà Nội'),
(103, N'45 Nguyễn Tất Thành, Hải Châu, Đà Nẵng');

-------------------------------------------------------------------------
-- CHẠY MÔ PHỎNG DỮ LIỆU ĐỂ TRIGGER TỰ ĐỘNG TÍNH TOÁN
-------------------------------------------------------------------------

-- 1. Tạo Đơn đặt hàng (Trạng thái 1: Đã duyệt)
INSERT INTO DON_DAT_HANG (MaDonDatHang, MaKH, TenNguoiDaiDien, SoDienThoai, DiaChiGiaoHang, NguoiLapDonId, NguoiLapDon, ThoiGianTao, NgayHenGiao, TrangThaiDon) VALUES
('DH-150726-001', 101, N'Trần Văn Khách', '0909123456', N'123 Lê Lợi, P. Bến Thành, Q.1, TP.HCM',          'NV002', N'Nguyễn Văn Bán', '2026-07-15 08:30:00', '2026-07-25', 1),
('DH-150726-002', 102, N'Hà',             '0988777888', N'Tòa nhà Lotte, 54 Liễu Giai, Ba Đình, Hà Nội', 'NV002', N'Nguyễn Văn Bán', '2026-07-15 08:30:00', '2026-07-25', 1);

INSERT INTO CHI_TIET_DON_DAT_HANG (MaDonDatHang, MaSPCT, TongSoLuongDat) VALUES
('DH-150726-001', '010010002', 1000), ('DH-150726-001', '010010004', 500),
('DH-150726-002', '010010002', 250),  ('DH-150726-002', '010010004', 250);

-- 2. Tạo Lô sản xuất (Trigger TR_LO_SAN_XUAT_AFTER_INSERT TỰ ĐỘNG sinh chi tiết Lô và Tồn kho = 0)
INSERT INTO LO_SAN_XUAT (MaLo, MaDonDatHang, ThoiGianTao, NguoiTaoLoId, NguoiTaoLo, SoSPCT, TongSoLuongSanXuat, TrangThaiSanXuat, TrangThaiKiemDinh, TrangThaiKho) VALUES
('LO-150726-001', 'DH-150726-001', '2026-07-15 09:00:00', 'NV001', N'Giám đốc Admin', 2, 1500, 1, 0, 0);

UPDATE CHI_TIET_LO_SAN_XUAT SET NgayBatDauMay = '2026-07-16' WHERE MaLo = 'LO-150726-001';

-- Xưởng báo cáo May xong 100% -> Chuyển Trạng thái Lô sang 4 để qua bài kiểm tra của Trigger Nhập kho
UPDATE LO_SAN_XUAT SET TrangThaiSanXuat = 4 WHERE MaLo = 'LO-150726-001';

-- 3. Nhập kho thành phẩm (Trigger tự cộng vào SoLuongNhapKho và SoLuongChuaKiemDinh)
INSERT INTO PHIEU_NHAP_KHO (MaPhieuNhap, LoaiNhanPhieuNhap, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu) VALUES
('PN-160726-001', N'Nhập kho thành phẩm', '2026-07-16 17:00:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Nhập kho thành phẩm may lần 1');

INSERT INTO CHI_TIET_PHIEU_NHAP (MaPhieuNhap, MaSPCT, SoLuongNhap) VALUES
('PN-160726-001', '010010002', 1000), ('PN-160726-001', '010010004', 500);

-- 4. KCS Phát hiện lỗi trên áo XL (Cập nhật thủ công cho KCS)
UPDATE CHI_TIET_LO_TON_KHO SET SoLuongChuaKiemDinh = 0, SoLuongQcdat = 1000, SoLuongQcLoi = 0 WHERE MaSPCT = '010010002';
UPDATE CHI_TIET_LO_TON_KHO SET SoLuongChuaKiemDinh = 0, SoLuongQcdat = 300, SoLuongQcLoi = 200 WHERE MaSPCT = '010010004';

-- 5. Xuất kho sửa lỗi (Trigger tự cộng dồn vào SoLuongCanSua và đưa Lô về trạng thái QC = 2)
INSERT INTO PHIEU_XUAT_KHO (MaPhieuXuat, LoaiNhanPhieuXuat, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu) VALUES
('PX-170726-001', N'Xuất kho sửa lỗi', '2026-07-17 08:30:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Xuất 200 áo XL bị lỗi đường chỉ trả xưởng may lại');

INSERT INTO CHI_TIET_PHIEU_XUAT (MaPhieuXuat, MaSPCT, SoLuongXuat) VALUES
('PX-170726-001', '010010004', 200);

-- Xưởng sửa xong -> Cập nhật trạng thái Lô thành 3 để qua bài test Trigger
UPDATE LO_SAN_XUAT SET TrangThaiSanXuat = 3 WHERE MaLo = 'LO-150726-001';

-- 6. Nhập kho sau sửa (Trigger tự khôi phục Tồn kho và Trừ SoLuongCanSua về 0)
INSERT INTO PHIEU_NHAP_KHO (MaPhieuNhap, LoaiNhanPhieuNhap, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu) VALUES
('PN-180726-002', N'Nhập kho sau sửa', '2026-07-18 14:00:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Nhập kho 200 áo XL sau khi xưởng sửa lỗi');

INSERT INTO CHI_TIET_PHIEU_NHAP (MaPhieuNhap, MaSPCT, SoLuongNhap) VALUES
('PN-180726-002', '010010004', 200);

-- KCS Kiểm đạt 200 cái vừa sửa & Admin chốt lô
UPDATE CHI_TIET_LO_TON_KHO SET SoLuongChuaKiemDinh = 0, SoLuongQcdat = 500 WHERE MaSPCT = '010010004';
UPDATE LO_SAN_XUAT SET TrangThaiKiemDinh = 3, TrangThaiKho = 1 WHERE MaLo = 'LO-150726-001';
UPDATE DON_DAT_HANG SET TrangThaiDon = 3 WHERE MaDonDatHang = 'DH-150726-001';

-- 7. Xuất kho giao đợt 1
INSERT INTO PHIEU_XUAT_KHO (MaPhieuXuat, LoaiNhanPhieuXuat, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu) VALUES
('PX-190726-002', N'Xuất kho giao hàng', '2026-07-19 08:00:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Xuất kho giao hàng đợt 1 cho công ty Thời trang Việt');

INSERT INTO CHI_TIET_PHIEU_XUAT (MaPhieuXuat, MaSPCT, SoLuongXuat) VALUES
('PX-190726-002', '010010002', 500), ('PX-190726-002', '010010004', 200);

-- Giao hàng đợt 1 & Hoàn tất (Đổi trạng thái về 2 -> Trigger ghi nhận SoLuongDaGiao)
INSERT INTO PHIEU_GIAO_HANG (MaPhieuGiao, MaDonDatHang, MaPhieuXuat, MaLo, TenKH, TenNguoiDaiDien, SoDienThoai, DiaChiGiaoHang, NguoiLapPhieuId, NguoiLapPhieu, MaNhanVienGiaoHang, TenNhanVienGiaoHang, ThoiGianLap, GhiChuChuyenDi) VALUES
('PG-190726-001', 'DH-150726-001', 'PX-190726-002', 'LO-150726-001', N'Công ty Thời trang Việt', N'Trần Văn Khách', '0909123456', N'123 Lê Lợi, P. Bến Thành, Q.1, TP.HCM', 'NV006', N'Hoàng Văn Điều Vận', 'NV007', N'Nguyễn Văn Tài', '2026-07-19 08:30:00', N'Giao đợt 1 bằng xe tải 1.5 tấn');

INSERT INTO CHI_TIET_PHIEU_GIAO (MaPhieuGiao, MaSPCT, SoLuongCanGiao) VALUES
('PG-190726-001', '010010002', 500), ('PG-190726-001', '010010004', 200);

UPDATE PHIEU_GIAO_HANG SET TrangThaiGiaoHang = 2 WHERE MaPhieuGiao = 'PG-190726-001'; 

-- 8. Xuất kho giao đợt 2 & Thất bại (Giao xong cập nhật trạng thái về 3)
INSERT INTO PHIEU_XUAT_KHO (MaPhieuXuat, LoaiNhanPhieuXuat, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu) VALUES
('PX-200726-001', N'Xuất kho giao hàng', '2026-07-20 08:00:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Xuất kho giao đợt 2 (bị hoàn trả sau đó)');

INSERT INTO CHI_TIET_PHIEU_XUAT (MaPhieuXuat, MaSPCT, SoLuongXuat) VALUES
('PX-200726-001', '010010004', 100);

INSERT INTO PHIEU_GIAO_HANG (MaPhieuGiao, MaDonDatHang, MaPhieuXuat, MaLo, TenKH, TenNguoiDaiDien, SoDienThoai, DiaChiGiaoHang, NguoiLapPhieuId, NguoiLapPhieu, MaNhanVienGiaoHang, TenNhanVienGiaoHang, ThoiGianLap, GhiChuChuyenDi) VALUES
('PG-200726-001', 'DH-150726-001', 'PX-200726-001', 'LO-150726-001', N'Công ty Thời trang Việt', N'Trần Văn Khách', '0909123456', N'123 Lê Lợi, P. Bến Thành, Q.1, TP.HCM', 'NV006', N'Hoàng Văn Điều Vận', 'NV008', N'Trần Văn Xế', '2026-07-20 14:00:00', N'Khách hẹn dời ngày nhận, xe chở về kho');

INSERT INTO CHI_TIET_PHIEU_GIAO (MaPhieuGiao, MaSPCT, SoLuongCanGiao) VALUES
('PG-200726-001', '010010004', 100);

UPDATE PHIEU_GIAO_HANG SET TrangThaiGiaoHang = 3 WHERE MaPhieuGiao = 'PG-200726-001';

-- 9. Nhập hoàn trả (Trigger hồi phục lại hàng hóa về Kho)
INSERT INTO PHIEU_NHAP_KHO (MaPhieuNhap, LoaiNhanPhieuNhap, ThoiGianLap, MaLo, MaDonDatHang, NguoiLapPhieuId, NguoiLapPhieu, GhiChu, MaPhieuGiaoHoanTra) VALUES
('PN-200726-003', N'Nhập kho hàng bị hoàn trả','2026-07-20 16:30:00', 'LO-150726-001', 'DH-150726-001', 'NV005', N'Phạm Thị Kho', N'Nhập lại hàng từ Phiếu giao PG-200726-001 bị thất bại', 'PG-200726-001');

INSERT INTO CHI_TIET_PHIEU_NHAP (MaPhieuNhap, MaSPCT, SoLuongNhap) VALUES
('PN-200726-003', '010010004', 100);
GO

PRINT N'===================================================================================================';
PRINT N'---> KIẾN TẠO THÀNH CÔNG BẢN 22-1 ADVANCED: KHÔNG CÒN LỖI - CHẠY MƯỢT MÀ 100%! <---';
PRINT N'===================================================================================================';
GO
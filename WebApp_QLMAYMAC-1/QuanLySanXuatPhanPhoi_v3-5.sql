/*==============================================================================
  HỆ THỐNG QUẢN LÝ SẢN XUẤT VÀ PHÂN PHỐI HÀNG MAY MẶC
  Database Design - Microsoft SQL Server
  Chuẩn 3NF | Version 3.2 Enterprise Final
==============================================================================*/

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

CREATE TABLE VaiTro (
    MaVaiTro  INT           NOT NULL IDENTITY(1,1),
    TenVaiTro NVARCHAR(80)  NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_VaiTro           PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE      (TenVaiTro)
);
GO

CREATE TABLE BoPhan (
    MaBoPhan  INT           NOT NULL IDENTITY(1,1),
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    CONSTRAINT PK_BoPhan            PRIMARY KEY (MaBoPhan),
    CONSTRAINT UQ_BoPhan_TenBoPhan  UNIQUE      (TenBoPhan)
);
GO

CREATE TABLE ChucVu (
    MaChucVu  INT           NOT NULL IDENTITY(1,1),
    TenChucVu NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_ChucVu            PRIMARY KEY (MaChucVu),
    CONSTRAINT UQ_ChucVu_TenChucVu  UNIQUE      (TenChucVu)
);
GO

CREATE TABLE NhanVien (
    MaNhanVien  INT           NOT NULL IDENTITY(1,1),
    HoTen       NVARCHAR(100) NOT NULL,
    NgaySinh    DATE          NULL,
    GioiTinh    NVARCHAR(10)  NULL,
    SoDienThoai VARCHAR(15)   NULL,
    Email       VARCHAR(150)  NULL,
    DiaChi      NVARCHAR(300) NULL,
    MaBoPhan    INT           NULL,
    MaChucVu    INT           NULL,
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_NhanVien            PRIMARY KEY (MaNhanVien),
    CONSTRAINT FK_NhanVien_BoPhan     FOREIGN KEY (MaBoPhan) REFERENCES BoPhan(MaBoPhan),
    CONSTRAINT FK_NhanVien_ChucVu     FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu),
    CONSTRAINT CHK_NhanVien_GioiTinh  CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CONSTRAINT CHK_NhanVien_SoDT      CHECK (SoDienThoai IS NULL OR LEN(SoDienThoai) = 10),
    CONSTRAINT UQ_NhanVien_Email      UNIQUE (Email)
);
GO

CREATE TABLE TaiKhoan (
    MaTaiKhoan  INT          NOT NULL IDENTITY(1,1),
    MaNhanVien  INT          NOT NULL,
    TenDangNhap VARCHAR(50)  NOT NULL,
    MatKhau     VARCHAR(256) NOT NULL,
    MaVaiTro    INT          NOT NULL,
    TrangThai   TINYINT      NOT NULL DEFAULT 1,
    NgayTao     DATETIME     NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_TaiKhoan              PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT FK_TaiKhoan_NhanVien     FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_TaiKhoan_VaiTro       FOREIGN KEY (MaVaiTro)   REFERENCES VaiTro(MaVaiTro),
    CONSTRAINT UQ_TaiKhoan_NhanVien     UNIQUE (MaNhanVien),
    CONSTRAINT UQ_TaiKhoan_TenDangNhap  UNIQUE (TenDangNhap)
);
GO

CREATE TABLE LoaiSanPham (
    MaLoai    INT           NOT NULL IDENTITY(1,1),
    TenLoai   NVARCHAR(100) NOT NULL,
    MoTa      NVARCHAR(300) NULL,
    TrangThai BIT           NOT NULL DEFAULT 1,
    NgayTao   DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_LoaiSanPham         PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiSanPham_TenLoai UNIQUE      (TenLoai)
);
GO

CREATE TABLE MauSac (
    MaMau     INT          NOT NULL IDENTITY(1,1),
    TenMau    NVARCHAR(50) NOT NULL,
    MaHex     CHAR(7)      NULL,
    TrangThai BIT          NOT NULL DEFAULT 1,
    CONSTRAINT PK_MauSac        PRIMARY KEY (MaMau),
    CONSTRAINT UQ_MauSac_TenMau UNIQUE      (TenMau),
    CONSTRAINT CHK_MauSac_MaHex CHECK (
        MaHex IS NULL OR (LEN(MaHex) = 7 AND MaHex LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
    )
);
GO

CREATE TABLE KichThuoc (
    MaSize    INT          NOT NULL IDENTITY(1,1),
    TenSize   NVARCHAR(20) NOT NULL,
    TrangThai BIT          NOT NULL DEFAULT 1,
    CONSTRAINT PK_KichThuoc         PRIMARY KEY (MaSize),
    CONSTRAINT UQ_KichThuoc_TenSize UNIQUE      (TenSize)
);
GO

CREATE TABLE SanPham (
    MaSanPham   INT           NOT NULL IDENTITY(1,1),
    TenSanPham  NVARCHAR(150) NOT NULL,
    MaLoai      INT           NOT NULL,
    MoTa        NVARCHAR(500) NULL,
    DonViTinh   NVARCHAR(30)  NOT NULL DEFAULT N'Cái',
    HinhAnh     NVARCHAR(500) NULL,  
    TrangThai   BIT           NOT NULL DEFAULT 1,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_SanPham           PRIMARY KEY (MaSanPham),
    CONSTRAINT FK_SanPham_LoaiSP    FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai),
    CONSTRAINT UQ_SanPham_TenMaLoai UNIQUE (TenSanPham, MaLoai)
);
GO

CREATE TABLE SanPham_MauSac (
    MaSanPham INT NOT NULL,
    MaMau     INT NOT NULL,
    CONSTRAINT PK_SanPham_MauSac PRIMARY KEY (MaSanPham, MaMau),
    CONSTRAINT FK_SPMau_SanPham  FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPMau_MauSac   FOREIGN KEY (MaMau)     REFERENCES MauSac(MaMau)
);
GO

CREATE TABLE SanPham_KichThuoc (
    MaSanPham INT NOT NULL,
    MaSize    INT NOT NULL,
    CONSTRAINT PK_SanPham_KichThuoc PRIMARY KEY (MaSanPham, MaSize),
    CONSTRAINT FK_SPSize_SanPham    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPSize_KichThuoc  FOREIGN KEY (MaSize)    REFERENCES KichThuoc(MaSize)
);
GO

CREATE TABLE SanPhamChiTiet (
    MaChiTiet          INT           NOT NULL IDENTITY(1,1),
    MaSanPham          INT           NOT NULL,
    MaMau              INT           NOT NULL,
    MaSize             INT           NOT NULL,
    NgaySanXuat        DATE          NOT NULL,
    SoLuongSanXuat     INT           NOT NULL,
    SoLuongDat         INT           NULL,
    SoLuongKhongDat    INT           NULL,
    TiLeDat AS (
        CASE WHEN SoLuongDat IS NOT NULL AND SoLuongSanXuat > 0 THEN CAST(SoLuongDat * 100.0 / SoLuongSanXuat AS DECIMAL(5,2)) ELSE NULL END
    ) PERSISTED,
    TrangThaiKiemDinh  NVARCHAR(30)  NOT NULL DEFAULT N'Chờ kiểm định',
    NguoiSanXuatId     INT           NOT NULL,
    NguoiKiemDinhId    INT           NULL,
    NguoiSuaLoiId      INT           NULL, 
    GhiChu             NVARCHAR(500) NULL,
    NgayTao            DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCapNhat        DATETIME      NOT NULL DEFAULT GETDATE(),

    CONSTRAINT PK_SanPhamChiTiet               PRIMARY KEY (MaChiTiet),
    CONSTRAINT FK_SPCT_SanPham                 FOREIGN KEY (MaSanPham)       REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_SPCT_MauSac                  FOREIGN KEY (MaMau)           REFERENCES MauSac(MaMau),
    CONSTRAINT FK_SPCT_KichThuoc               FOREIGN KEY (MaSize)          REFERENCES KichThuoc(MaSize),
    CONSTRAINT FK_SPCT_NguoiSanXuat            FOREIGN KEY (NguoiSanXuatId)  REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_SPCT_NguoiKiemDinh           FOREIGN KEY (NguoiKiemDinhId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_SPCT_NguoiSuaLoi             FOREIGN KEY (NguoiSuaLoiId)   REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_SPCT_TrangThaiKiemDinh      CHECK (TrangThaiKiemDinh IN (N'Chờ kiểm định', N'Đang sửa lỗi', N'Đã kiểm định')),
    CONSTRAINT CHK_SPCT_ToanVenSoLuong         CHECK (SoLuongDat IS NULL OR SoLuongKhongDat IS NULL OR (SoLuongDat + SoLuongKhongDat <= SoLuongSanXuat)),
    CONSTRAINT CHK_SPCT_ChongSoAm CHECK (SoLuongSanXuat > 0 AND (SoLuongDat IS NULL OR SoLuongDat >= 0) AND (SoLuongKhongDat IS NULL OR SoLuongKhongDat >= 0))
);
GO

CREATE TABLE LichSuKiemDinh (
    MaLichSu        INT           NOT NULL IDENTITY(1,1),
    MaChiTiet       INT           NOT NULL,
    LanKiemDinh     INT           NOT NULL,
    SoLuongDat      INT           NOT NULL,
    SoLuongKhongDat INT           NOT NULL,
    NguoiKiemDinhId INT           NOT NULL,
    NgayKiemDinh    DATETIME      NOT NULL DEFAULT GETDATE(),
    GhiChu          NVARCHAR(500) NULL,
    CONSTRAINT PK_LichSuKiemDinh        PRIMARY KEY (MaLichSu),
    CONSTRAINT FK_LSKD_ChiTiet          FOREIGN KEY (MaChiTiet)       REFERENCES SanPhamChiTiet(MaChiTiet),
    CONSTRAINT FK_LSKD_NguoiKiemDinh    FOREIGN KEY (NguoiKiemDinhId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_LSKD_SoLuong         CHECK (SoLuongDat >= 0 AND SoLuongKhongDat >= 0),
    CONSTRAINT UQ_LSKD_ChiTiet_Lan      UNIQUE (MaChiTiet, LanKiemDinh)
);
GO

CREATE TABLE Kho (
    MaKho       INT NOT NULL IDENTITY(1,1),
    MaSanPham   INT NOT NULL,
    MaMau       INT NOT NULL,
    MaSize      INT NOT NULL,
    SoLuongTon  INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_Kho              PRIMARY KEY (MaKho),
    CONSTRAINT FK_Kho_SanPham      FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_Kho_MauSac       FOREIGN KEY (MaMau)     REFERENCES MauSac(MaMau),
    CONSTRAINT FK_Kho_KichThuoc    FOREIGN KEY (MaSize)    REFERENCES KichThuoc(MaSize),
    CONSTRAINT UQ_Kho_CauHinh      UNIQUE (MaSanPham, MaMau, MaSize),
    CONSTRAINT CHK_Kho_SoLuongTon  CHECK (SoLuongTon >= 0)
);
GO

CREATE TABLE PhieuNhapXuatKho (
    MaPhieu           INT           NOT NULL IDENTITY(1,1),
    MaChiTiet         INT           NOT NULL,
    LoaiPhieu         NVARCHAR(30)  NOT NULL,
    SoLuong           INT           NOT NULL,
    NgayLap           DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    NguoiLapId        INT           NOT NULL,
    GhiChu            NVARCHAR(500) NULL,
    CONSTRAINT PK_PhieuNhapXuatKho        PRIMARY KEY (MaPhieu),
    CONSTRAINT FK_Phieu_SanPhamChiTiet    FOREIGN KEY (MaChiTiet)  REFERENCES SanPhamChiTiet(MaChiTiet),
    CONSTRAINT FK_Phieu_NguoiLap          FOREIGN KEY (NguoiLapId) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT CHK_Phieu_LoaiPhieu        CHECK (LoaiPhieu IN (N'Nhập sản xuất', N'Xuất sửa lỗi', N'Nhập sau sửa lỗi')),
    CONSTRAINT CHK_Phieu_SoLuong          CHECK (SoLuong > 0)
);
GO

CREATE NONCLUSTERED INDEX IX_NhanVien_HoTen       ON NhanVien  (HoTen);
CREATE NONCLUSTERED INDEX IX_TaiKhoan_TenDangNhap ON TaiKhoan  (TenDangNhap);
CREATE NONCLUSTERED INDEX IX_SanPham_TenSanPham   ON SanPham   (TenSanPham);
CREATE NONCLUSTERED INDEX IX_SanPham_MaLoai       ON SanPham   (MaLoai);
CREATE NONCLUSTERED INDEX IX_SPCT_SanPham         ON SanPhamChiTiet (MaSanPham);
CREATE NONCLUSTERED INDEX IX_SPCT_TrangThai       ON SanPhamChiTiet (TrangThaiKiemDinh);
CREATE NONCLUSTERED INDEX IX_Phieu_MaChiTiet      ON PhieuNhapXuatKho (MaChiTiet);
CREATE NONCLUSTERED INDEX IX_Kho_CauHinh          ON Kho (MaSanPham, MaMau, MaSize);
CREATE NONCLUSTERED INDEX IX_LSKD_MaChiTiet       ON LichSuKiemDinh (MaChiTiet);
CREATE NONCLUSTERED INDEX IX_LSKD_NguoiKiemDinh   ON LichSuKiemDinh (NguoiKiemDinhId);
CREATE NONCLUSTERED INDEX IX_LSKD_ChiTiet_Lan     ON LichSuKiemDinh (MaChiTiet, LanKiemDinh DESC);
GO

CREATE TRIGGER TR_LoaiSanPham_KiemTraTruocKhiXoa ON LoaiSanPham INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM SanPham sp INNER JOIN deleted d ON sp.MaLoai = d.MaLoai)
    BEGIN RAISERROR(N'[TR-01] Không thể xoá loại sản phẩm.', 16, 1); RETURN; END
    DELETE FROM LoaiSanPham WHERE MaLoai IN (SELECT MaLoai FROM deleted);
END;
GO

CREATE TRIGGER TR_NhanVien_KiemTraTruocKhiXoa ON NhanVien INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM TaiKhoan tk INNER JOIN deleted d ON tk.MaNhanVien = d.MaNhanVien WHERE tk.TrangThai = 1)
    BEGIN RAISERROR(N'[TR-02] Không thể xoá nhân viên đang có tài khoản.', 16, 1); RETURN; END
    DELETE FROM TaiKhoan WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
    DELETE FROM NhanVien WHERE MaNhanVien IN (SELECT MaNhanVien FROM deleted);
END;
GO

CREATE TRIGGER TR_TaiKhoan_BaoVeAdminCuoi ON TaiKhoan AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThai) RETURN;
    DECLARE @MaVaiTroAdmin INT; SELECT @MaVaiTroAdmin = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Admin';
    IF @MaVaiTroAdmin IS NOT NULL AND NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE MaVaiTro = @MaVaiTroAdmin AND TrangThai = 1)
    BEGIN RAISERROR(N'[TR-03] Không thể khoá Admin cuối cùng.', 16, 1); ROLLBACK TRANSACTION; END
END;
GO

CREATE TRIGGER TR_NhanVien_CapNhatThoiGian ON NhanVien AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(NgayCapNhat) UPDATE NhanVien SET NgayCapNhat = GETDATE() WHERE MaNhanVien IN (SELECT MaNhanVien FROM inserted);
END;
GO

CREATE TRIGGER TR_SanPham_CapNhatThoiGian ON SanPham AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(NgayCapNhat) UPDATE SanPham SET NgayCapNhat = GETDATE() WHERE MaSanPham IN (SELECT MaSanPham FROM inserted);
END;
GO

CREATE TRIGGER TR_TaiKhoan_KiemTraNhanVienConLam ON TaiKhoan AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM NhanVien nv INNER JOIN inserted i ON nv.MaNhanVien = i.MaNhanVien WHERE nv.TrangThai = 0)
    BEGIN RAISERROR(N'[TR-07] Không thể cấp tài khoản cho nhân viên đã nghỉ.', 16, 1); ROLLBACK TRANSACTION; END
END;
GO

CREATE TRIGGER TR_SPCT_KiemTraMauVaSize ON SanPhamChiTiet AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i LEFT JOIN MauSac ms ON i.MaMau = ms.MaMau WHERE ms.TrangThai = 0 OR NOT EXISTS (SELECT 1 FROM SanPham_MauSac WHERE MaSanPham = i.MaSanPham AND MaMau = i.MaMau))
    BEGIN RAISERROR(N'[TR-08] Màu không hợp lệ.', 16, 1); ROLLBACK TRANSACTION; RETURN; END
    IF EXISTS (SELECT 1 FROM inserted i LEFT JOIN KichThuoc kt ON i.MaSize = kt.MaSize WHERE kt.TrangThai = 0 OR NOT EXISTS (SELECT 1 FROM SanPham_KichThuoc WHERE MaSanPham = i.MaSanPham AND MaSize = i.MaSize))
    BEGIN RAISERROR(N'[TR-08] Size không hợp lệ.', 16, 1); ROLLBACK TRANSACTION; RETURN; END
END;
GO

CREATE TRIGGER TR_Phieu_CapNhatKho ON PhieuNhapXuatKho AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    -- Lưu ý: TotalXuat chỉ tính 'Xuất sửa lỗi'. Nếu bổ sung loại phiếu xuất mới
    -- (ví dụ: xuất bán, xuất hủy), cần cập nhật điều kiện CASE bên dưới và CHK_Phieu_LoaiPhieu.
    ;WITH InsertedAgg AS (
        SELECT s.MaSanPham, s.MaMau, s.MaSize,
               SUM(CASE WHEN i.LoaiPhieu IN (N'Nhập sản xuất', N'Nhập sau sửa lỗi') THEN i.SoLuong ELSE 0 END) AS TotalNhap,
               SUM(CASE WHEN i.LoaiPhieu = N'Xuất sửa lỗi'                          THEN i.SoLuong ELSE 0 END) AS TotalXuat
        FROM inserted i INNER JOIN SanPhamChiTiet s ON i.MaChiTiet = s.MaChiTiet
        GROUP BY s.MaSanPham, s.MaMau, s.MaSize
    )
    MERGE Kho WITH (HOLDLOCK) AS k
    USING InsertedAgg AS ia
    ON (k.MaSanPham = ia.MaSanPham AND k.MaMau = ia.MaMau AND k.MaSize = ia.MaSize)
    WHEN MATCHED THEN UPDATE SET SoLuongTon = k.SoLuongTon + ia.TotalNhap - ia.TotalXuat
    WHEN NOT MATCHED THEN INSERT (MaSanPham, MaMau, MaSize, SoLuongTon) VALUES (ia.MaSanPham, ia.MaMau, ia.MaSize, ia.TotalNhap - ia.TotalXuat);
    IF EXISTS (SELECT 1 FROM Kho WHERE SoLuongTon < 0)
    BEGIN RAISERROR(N'[TR-12] Lỗi kho âm.', 16, 1); ROLLBACK TRANSACTION; END
END;
GO

CREATE TRIGGER TR_LichSuKiemDinh_CapNhatLo ON LichSuKiemDinh AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    -- Chặn insert vào lô đã chốt
    IF EXISTS (SELECT 1 FROM inserted i INNER JOIN SanPhamChiTiet spct ON i.MaChiTiet = spct.MaChiTiet WHERE spct.TrangThaiKiemDinh = N'Đã kiểm định')
    BEGIN RAISERROR(N'[TR-13] Lô đã chốt.', 16, 1); ROLLBACK TRANSACTION; RETURN; END

    -- Cập nhật số lượng và người kiểm định từ lần kiểm định mới nhất
    ;WITH LatestInsert AS (
        SELECT MaChiTiet, SoLuongDat, SoLuongKhongDat, NguoiKiemDinhId, ROW_NUMBER() OVER(PARTITION BY MaChiTiet ORDER BY LanKiemDinh DESC) as rn FROM inserted
    )
    UPDATE spct
    SET spct.SoLuongDat       = li.SoLuongDat,
        spct.SoLuongKhongDat  = li.SoLuongKhongDat,
        spct.NguoiKiemDinhId  = li.NguoiKiemDinhId,
        -- Cập nhật TrangThaiKiemDinh ngay tại trigger để đảm bảo toàn vẹn dữ liệu
        -- dù insert trực tiếp hay qua SP_NhapKetQuaKiemDinh_V3
        spct.TrangThaiKiemDinh = CASE
            WHEN li.SoLuongKhongDat > 0                                      THEN N'Đang sửa lỗi'
            WHEN li.SoLuongDat = spct.SoLuongSanXuat AND li.SoLuongKhongDat = 0 THEN N'Đã kiểm định'
            ELSE spct.TrangThaiKiemDinh
        END,
        spct.NgayCapNhat = GETDATE()
    FROM SanPhamChiTiet spct INNER JOIN LatestInsert li ON spct.MaChiTiet = li.MaChiTiet WHERE li.rn = 1;
END;
GO

CREATE PROCEDURE SP_NgungKinhDoanhSanPham @MaSanPham INT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE SanPham SET TrangThai = 0 WHERE MaSanPham = @MaSanPham;
    SELECT 1 AS KetQua, N'Thành công.' AS ThongBao;
END;
GO

CREATE PROCEDURE SP_NhapKetQuaKiemDinh_V3
    @MaChiTiet INT, @SoLuongDat INT, @SoLuongKhongDat INT, @NguoiKiemDinhId INT, @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @SoLuongSanXuat INT; SELECT @SoLuongSanXuat = SoLuongSanXuat FROM SanPhamChiTiet WITH (UPDLOCK) WHERE MaChiTiet = @MaChiTiet;
        IF @SoLuongSanXuat IS NULL OR @SoLuongDat + @SoLuongKhongDat > @SoLuongSanXuat BEGIN ROLLBACK; SELECT 0 AS KetQua, N'Lỗi lô hoặc số lượng.' AS ThongBao; RETURN; END
        DECLARE @LanQC INT; SELECT @LanQC = ISNULL(MAX(LanKiemDinh), 0) + 1 FROM LichSuKiemDinh WHERE MaChiTiet = @MaChiTiet;
        INSERT INTO LichSuKiemDinh (MaChiTiet, LanKiemDinh, SoLuongDat, SoLuongKhongDat, NguoiKiemDinhId, GhiChu) VALUES (@MaChiTiet, @LanQC, @SoLuongDat, @SoLuongKhongDat, @NguoiKiemDinhId, @GhiChu);
        IF @SoLuongKhongDat > 0 UPDATE SanPhamChiTiet SET TrangThaiKiemDinh = N'Đang sửa lỗi' WHERE MaChiTiet = @MaChiTiet;
        ELSE IF @SoLuongDat = @SoLuongSanXuat UPDATE SanPhamChiTiet SET TrangThaiKiemDinh = N'Đã kiểm định' WHERE MaChiTiet = @MaChiTiet;
        COMMIT; SELECT 1 AS KetQua, N'Thành công.' AS ThongBao;
    END TRY
    BEGIN CATCH ROLLBACK; SELECT 0 AS KetQua, ERROR_MESSAGE() AS ThongBao; END CATCH
END;
GO

CREATE PROCEDURE SP_ChotLo @MaChiTiet INT AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra lô tồn tại
    IF NOT EXISTS (SELECT 1 FROM SanPhamChiTiet WHERE MaChiTiet = @MaChiTiet)
    BEGIN SELECT 0 AS KetQua, N'[SP-ChotLo] Lô không tồn tại.' AS ThongBao; RETURN; END

    -- Kiểm tra trạng thái hiện tại: không chốt lô đang sửa lỗi chưa có kết quả QC
    DECLARE @TrangThai NVARCHAR(30);
    SELECT @TrangThai = TrangThaiKiemDinh FROM SanPhamChiTiet WHERE MaChiTiet = @MaChiTiet;

    IF @TrangThai = N'Đã kiểm định'
    BEGIN SELECT 0 AS KetQua, N'[SP-ChotLo] Lô đã được chốt trước đó.' AS ThongBao; RETURN; END

    IF @TrangThai = N'Đang sửa lỗi'
    BEGIN SELECT 0 AS KetQua, N'[SP-ChotLo] Lô đang sửa lỗi, cần nhập kết quả kiểm định trước khi chốt.' AS ThongBao; RETURN; END

    UPDATE SanPhamChiTiet SET TrangThaiKiemDinh = N'Đã kiểm định', NgayCapNhat = GETDATE() WHERE MaChiTiet = @MaChiTiet;
    SELECT 1 AS KetQua, N'Chốt lô thành công.' AS ThongBao;
END;
GO

CREATE VIEW V_DanhSachNhanVien AS
SELECT nv.MaNhanVien, nv.HoTen, nv.Email, bp.TenBoPhan, cv.TenChucVu, CASE nv.TrangThai WHEN 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ' END AS TrangThaiNV FROM NhanVien nv LEFT JOIN BoPhan bp ON nv.MaBoPhan = bp.MaBoPhan LEFT JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu;
GO

CREATE VIEW V_DanhSachSanPham AS
SELECT sp.MaSanPham, sp.TenSanPham, lsp.TenLoai, sp.TrangThai FROM SanPham sp INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai;
GO

CREATE VIEW V_TonKho AS
WITH AggPhieu AS (
    SELECT s.MaSanPham, s.MaMau, s.MaSize,
           SUM(CASE WHEN p.LoaiPhieu IN (N'Nhập sản xuất', N'Nhập sau sửa lỗi') THEN p.SoLuong ELSE 0 END) AS TongNhap,
           SUM(CASE WHEN p.LoaiPhieu = N'Xuất sửa lỗi' THEN p.SoLuong ELSE 0 END) AS TongXuat
    FROM PhieuNhapXuatKho p INNER JOIN SanPhamChiTiet s ON p.MaChiTiet = s.MaChiTiet GROUP BY s.MaSanPham, s.MaMau, s.MaSize
)
SELECT k.MaKho, sp.TenSanPham, k.SoLuongTon, ISNULL(agg.TongNhap, 0) AS TongNhap, ISNULL(agg.TongXuat, 0) AS TongXuat FROM Kho k INNER JOIN SanPham sp ON k.MaSanPham = sp.MaSanPham LEFT JOIN AggPhieu agg ON k.MaSanPham = agg.MaSanPham AND k.MaMau = agg.MaMau AND k.MaSize = agg.MaSize;
GO

CREATE OR ALTER VIEW V_LichSuPhieuKho AS
SELECT p.MaPhieu, p.LoaiPhieu, p.SoLuong, p.NgayLap, nv_lap.HoTen AS NguoiLap,
       sp.TenSanPham, lsp.TenLoai, ms.TenMau, kt.TenSize, p.GhiChu
FROM PhieuNhapXuatKho p
     INNER JOIN SanPhamChiTiet spct ON p.MaChiTiet = spct.MaChiTiet
     INNER JOIN NhanVien nv_lap ON p.NguoiLapId = nv_lap.MaNhanVien
     INNER JOIN SanPham sp ON spct.MaSanPham = sp.MaSanPham
     INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
     INNER JOIN MauSac ms ON spct.MaMau = ms.MaMau
     INNER JOIN KichThuoc kt ON spct.MaSize = kt.MaSize;
GO


/*==============================================================================
  PHẦN 6: DỮ LIỆU MẪU (SEED DATA - TỰ ĐỘNG KHỞI TẠO)
==============================================================================*/

-- 6.1 Khởi tạo phân quyền, sơ đồ tổ chức phòng ban
INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
    (N'Admin', N'Quản trị toàn bộ hệ thống'), (N'QuanLySanXuat', N'Quản lý sản xuất'),
    (N'QuanLyKiemDinhChatLuong', N'Kiểm định'), (N'QuanLyKho', N'Kho');
INSERT INTO BoPhan (TenBoPhan, MoTa) VALUES
    (N'Ban Giám Đốc', N''), (N'Sản Xuất', N''), (N'Kiểm Định Chất Lượng', N''), (N'Kho', N'');
INSERT INTO ChucVu (TenChucVu) VALUES (N'Giám Đốc'), (N'Quản Lý'), (N'Nhân Viên');

-- 6.2 Cài đặt thông tin tài khoản mẫu
INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, MaBoPhan, MaChucVu)
VALUES
    (N'Nguyễn Văn An', '1985-01-15', N'Nam', '0901234567', 'an.nv@company.com', 1, 1),
    (N'Trần Thị Bình', '1990-03-20', N'Nữ',  '0912345678', 'binh.tt@company.com', 2, 2),
    (N'Lê Văn Cường',  '1988-07-10', N'Nam', '0923456789', 'cuong.lv@company.com', 3, 2),
    (N'Phạm Thị Dung', '1992-11-05', N'Nữ',  '0934567890', 'dung.pt@company.com', 4, 2);

DECLARE @Hash VARCHAR(256) = '$2a$12$ALJS0HXIMdPJ6n8yddukUuDqL4g6MQHaSRIR1M4fo8GyNCk7./udu';
INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, MaVaiTro) VALUES
    (1, 'admin', @Hash, 1), (2, 'sanxuat01', @Hash, 2),
    (3, 'kiemdinh01', @Hash, 3), (4, 'kho01', @Hash, 4);

-- 6.3 Danh mục thuộc tính
INSERT INTO LoaiSanPham (TenLoai) VALUES (N'Áo'), (N'Quần');
INSERT INTO MauSac (TenMau, MaHex) VALUES (N'Trắng', '#FFFFFF'), (N'Đen', '#000000');
INSERT INTO KichThuoc (TenSize) VALUES (N'M'), (N'L'), (N'XL');

-- 6.4 Sản phẩm
INSERT INTO SanPham (TenSanPham, MaLoai, HinhAnh) VALUES
    (N'Áo Polo Nam', 1, N'ao_polo_nam.png'),
    (N'Quần Kaki Nam', 2, N'quan_kaki.jpg');
INSERT INTO SanPham_MauSac (MaSanPham, MaMau) VALUES (1,1), (1,2), (2,2);
INSERT INTO SanPham_KichThuoc (MaSanPham, MaSize) VALUES (1,1), (1,2), (2,2), (2,3);

-- 6.5 Khởi tạo lô sản xuất
INSERT INTO SanPhamChiTiet (MaSanPham, MaMau, MaSize, NgaySanXuat, SoLuongSanXuat, NguoiSanXuatId, TrangThaiKiemDinh)
VALUES (1, 1, 1, '2026-06-01', 100, 2, N'Chờ kiểm định'), (1, 2, 2, '2026-06-02', 200, 2, N'Chờ kiểm định');

PRINT N'>> Dữ liệu mẫu đã được nạp thành công.';
GO
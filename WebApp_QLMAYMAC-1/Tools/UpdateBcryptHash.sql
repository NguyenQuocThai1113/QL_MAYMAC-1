-- Cập nhật mật khẩu tất cả tài khoản mẫu sang BCrypt hash
-- Mật khẩu gốc: 123456
-- BCrypt hash (workFactor=12): $2a$12$6yNIxvSLEAspBEhwxP8RG.JzWjf280fZQrT5C01yH75pNVqQ0OKca

USE QuanLySanXuatPhanPhoi;
GO

DECLARE @BcryptHash VARCHAR(256) = '$2a$12$6yNIxvSLEAspBEhwxP8RG.JzWjf280fZQrT5C01yH75pNVqQ0OKca';

UPDATE TaiKhoan SET MatKhau = @BcryptHash;
GO

-- Kiểm tra kết quả?
SELECT
    MaTaiKhoan,
    TenDangNhap,
    LEN(MatKhau) AS DooDaiHash,
    LEFT(MatKhau, 7) AS KieuHash,   -- Phải là '$2a$12$'
    TrangThai
FROM TaiKhoan;
GO

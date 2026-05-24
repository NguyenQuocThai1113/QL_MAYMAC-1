-- Cập nhật mật khẩu tất cả tài khoản mẫu sang BCrypt hash
-- Mật khẩu gốc: Password@123
-- BCrypt hash (workFactor=12): $2a$12$ALJS0HXIMdPJ6n8yddukUuDqL4g6MQHaSRIR1M4fo8GyNCk7./udu

USE QuanLySanXuatPhanPhoi;
GO

DECLARE @BcryptHash VARCHAR(256) = '$2a$12$ALJS0HXIMdPJ6n8yddukUuDqL4g6MQHaSRIR1M4fo8GyNCk7./udu';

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

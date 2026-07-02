using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Services
{
    public interface IJwtService
    {
        string TaoToken(TaiKhoan taiKhoan);
    }

    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string TaoToken(TaiKhoan taiKhoan)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var boPhan = taiKhoan.MaNhanVienNavigation?.MaBoPhanNavigation?.TenBoPhan ?? "Chưa Phân Công";
            var chucVu = taiKhoan.MaNhanVienNavigation?.MaChucVuNavigation?.TenChucVu ?? "Chưa Phân Công";

            // Tạo các Claim cơ bản
            var claimsList = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, taiKhoan.MaNhanVien),
                new Claim(ClaimTypes.Name,           taiKhoan.MaNhanVien),
                new Claim("MaNhanVien",              taiKhoan.MaNhanVien),
                new Claim("HoTen",                   taiKhoan.MaNhanVienNavigation?.HoTen ?? ""),
                new Claim("BoPhan",                  boPhan),
                new Claim("ChucVu",                  chucVu),
                
                // 1. Phân quyền thô theo Chức vụ
                new Claim(ClaimTypes.Role,           chucVu),
                
                // 2. Phân quyền thô theo Bộ phận
                new Claim(ClaimTypes.Role,           boPhan),
                
                // 3. Phân quyền chi tiết kết hợp tinh tế: "Bộ phận - Chức vụ"
                new Claim(ClaimTypes.Role,           $"{boPhan} - {chucVu}")
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claimsList,
                expires: DateTime.UtcNow.AddHours(
                    double.Parse(_config["Jwt:ExpiresHours"] ?? "8")),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
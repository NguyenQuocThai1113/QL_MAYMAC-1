using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin - Admin")]
    public class ChucVuController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ChucVuController(AppDbContext db) => _db = db;

        // GET api/chucvu
        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.ChucVus
                .OrderBy(c => c.MaChucVu)
                .Select(c => new { c.MaChucVu, c.TenChucVu })
                .ToListAsync();
            return Ok(result);
        }
    }
}

/*
 [
  {
    "maChucVu": 1,
    "tenChucVu": "Admin"
  },
  {
    "maChucVu": 2,
    "tenChucVu": "Quản lý"
  },
  {
    "maChucVu": 3,
    "tenChucVu": "Nhân viên"
  },
  {
    "maChucVu": 4,
    "tenChucVu": "Chưa phân công"
  }
]
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VaiTroController : ControllerBase
    {
        private readonly AppDbContext _db;
        public VaiTroController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.VaiTros
                .OrderBy(v => v.TenVaiTro)
                .Select(v => new { v.MaVaiTro, v.TenVaiTro })
                .ToListAsync();
            return Ok(result);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BoPhanController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BoPhanController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.BoPhan
                .OrderBy(b => b.TenBoPhan)
                .Select(b => new { b.MaBoPhan, b.TenBoPhan, b.MoTa })
                .ToListAsync();
            return Ok(result);
        }
    }
}

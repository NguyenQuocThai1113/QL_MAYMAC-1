using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Data;

namespace WebApp_QLMAYMAC_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin - Admin")]
    public class BoPhanController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BoPhanController(AppDbContext db) => _db = db;

        // GET api/bophan
        [HttpGet]
        public async Task<IActionResult> DanhSach()
        {
            var result = await _db.BoPhans
                .OrderBy(b => b.MaBoPhan)
                .Select(b => new { b.MaBoPhan, b.TenBoPhan })
                .ToListAsync();
            return Ok(result);
        }
    }
}

/*
 [
  {
    "maBoPhan": 1,
    "tenBoPhan": "Admin"
  },
  {
    "maBoPhan": 2,
    "tenBoPhan": "Bán hàng"
  },
  {
    "maBoPhan": 3,
    "tenBoPhan": "Sản xuất"
  },
  {
    "maBoPhan": 4,
    "tenBoPhan": "Kiểm định Chất lượng"
  },
  {
    "maBoPhan": 5,
    "tenBoPhan": "Kho"
  },
  {
    "maBoPhan": 6,
    "tenBoPhan": "Giao hàng"
  },
  {
    "maBoPhan": 7,
    "tenBoPhan": "Chưa phân công"
  }
]
*/
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebApp_QLMAYMAC_1.Data;
using WebApp_QLMAYMAC_1.DTOs;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Controllers
{
    public class ThemSanPhamDto
    {
        public string TenSanPham { get; set; } = null!;
        public int MaLoai { get; set; }
        public string DonVi { get; set; } = "Cái";
        public string? MoTa { get; set; }
        public byte TrangThai { get; set; } = 1;
        public List<string> UrlHinhAnhs { get; set; } = new();
        public List<string> UrlThietKes { get; set; } = new();
    }

    public class CapNhatSanPhamDto
    {
        public string TenSanPham { get; set; } = null!;
        public int MaLoai { get; set; }
        public string DonVi { get; set; } = "Cái";
        public string? MoTa { get; set; }
        public byte TrangThai { get; set; } = 1;
        public List<string> UrlHinhAnhs { get; set; } = new();
        public List<string> UrlThietKes { get; set; } = new();
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SanPhamController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public SanPhamController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> DanhSach(
            [FromQuery] string? tuKhoa,
            [FromQuery] int? maLoai,
            [FromQuery] string? donVi,
            [FromQuery] byte? trangThai)
        {
            var query = _db.SanPhams
                .Include(sp => sp.MaLoaiNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();

                bool isDangKinhDoanh = "đang kinh doanh".Contains(kw) || "đang".Contains(kw);
                bool isNgungKinhDoanh = "ngừng kinh doanh".Contains(kw) || "đã ngừng kinh doanh".Contains(kw) || "ngừng".Contains(kw) || "ngung".Contains(kw);

                query = query.Where(sp =>
                    sp.MaSp.ToLower().Contains(kw) ||
                    sp.TenSp.ToLower().Contains(kw) ||
                    sp.DonVi.ToLower().Contains(kw) ||
                    (isDangKinhDoanh && sp.TrangThai == 1) ||
                    (isNgungKinhDoanh && sp.TrangThai == 0)
                );
            }
            if (maLoai.HasValue)
            {
                query = query.Where(sp => sp.MaLoai == maLoai.Value);
            }
            if (!string.IsNullOrWhiteSpace(donVi))
            {
                var dv = donVi.Trim();
                query = query.Where(sp => sp.DonVi.Contains(dv));
            }
            if (trangThai.HasValue)
            {
                query = query.Where(sp => sp.TrangThai == trangThai.Value);
            }

            var result = await query
                .OrderBy(sp => sp.MaSp)
                .Select(sp => new
                {
                    sp.MaSp,
                    sp.TenSp,
                    sp.MaLoai,
                    TenLoaiSanPham = sp.MaLoaiNavigation.TenLoai,
                    sp.DonVi,
                    sp.TrangThai,
                    TenTrangThai = sp.TrangThai == 1 ? "Đang kinh doanh" : "Đã ngừng kinh doanh"
                }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(string id)
        {
            var sp = await _db.SanPhams
                .Include(s => s.MaLoaiNavigation)
                .FirstOrDefaultAsync(s => s.MaSp == id);

            if (sp == null)
            {
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });
            }

            var hinhAnhs = await _db.SanPhamHinhAnhs
                .Where(h => h.MaSp == id)
                .OrderByDescending(h => h.LaAnhChinh)
                .Select(h => new { h.MaHinhAnh, h.DuongDan, h.LaAnhChinh, h.NgayTao })
                .ToListAsync();

            var thietKes = await _db.SanPhamFileThietKes
                .Where(t => t.MaSp == id)
                .Select(t => new { t.MaThietKe, t.TenTaiLieu, t.DuongDan, t.LoaiFile, t.NgayTao })
                .ToListAsync();

            return Ok(new
            {
                sp.MaSp,
                sp.TenSp,
                sp.MaLoai,
                TenLoaiSanPham = sp.MaLoaiNavigation.TenLoai,
                sp.DonVi,
                sp.MoTa,
                sp.TrangThai,
                TenTrangThai = sp.TrangThai == 1 ? "Đang kinh doanh" : "Đã ngừng kinh doanh",
                sp.NgayTao,
                sp.NgayCapNhat,
                HinhAnhs = hinhAnhs,
                ThietKes = thietKes
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemSanPhamDto req)
        {
            if (string.IsNullOrWhiteSpace(req.TenSanPham))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên sản phẩm không được để trống." });

            var loai = await _db.LoaiSanPhams.FindAsync(req.MaLoai);
            if (loai == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Loại sản phẩm không tồn tại." });

            string prefix = req.MaLoai.ToString("D2");
            var existingIds = await _db.SanPhams
                .Where(s => s.MaSp.StartsWith(prefix))
                .Select(s => s.MaSp)
                .ToListAsync();

            int nextNum = existingIds
                .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            string maSp = $"{prefix}{nextNum:D3}";

            var sp = new SanPham
            {
                MaSp = maSp,
                TenSp = req.TenSanPham.Trim(),
                MaLoai = req.MaLoai,
                MoTa = req.MoTa?.Trim(),
                DonVi = req.DonVi.Trim(),
                TrangThai = req.TrangThai,
                NgayTao = DateTime.Now,
                NgayCapNhat = DateTime.Now
            };

            _db.SanPhams.Add(sp);
            await _db.SaveChangesAsync();

            string rootPath = _env.WebRootPath ?? Directory.GetCurrentDirectory();

            if (req.UrlHinhAnhs != null && req.UrlHinhAnhs.Any())
            {
                bool daSetAnhChinh = false;
                foreach (var path in req.UrlHinhAnhs)
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    string processedPath = ProcessLocalFile(rootPath, maSp, "HinhAnh", path);

                    var hinhAnh = new SanPhamHinhAnh
                    {
                        MaSp = maSp,
                        DuongDan = processedPath,
                        LaAnhChinh = !daSetAnhChinh,
                        NgayTao = DateTime.Now
                    };
                    _db.SanPhamHinhAnhs.Add(hinhAnh);
                    daSetAnhChinh = true;
                }
            }

            if (req.UrlThietKes != null && req.UrlThietKes.Any())
            {
                foreach (var path in req.UrlThietKes)
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    string processedPath = ProcessLocalFile(rootPath, maSp, "ThietKe", path);

                    string fileName = Path.GetFileName(processedPath);
                    string ext = Path.GetExtension(fileName).ToLower().TrimStart('.');

                    var thietKe = new SanPhamFileThietKe
                    {
                        MaSp = maSp,
                        TenTaiLieu = fileName,
                        DuongDan = processedPath,
                        LoaiFile = ext,
                        NgayTao = DateTime.Now
                    };
                    _db.SanPhamFileThietKes.Add(thietKe);
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                ThanhCong = true,
                ThongBao = "Thêm sản phẩm thành công.",
                Data = new { MaSanPham = maSp }
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> CapNhat(string id, [FromBody] CapNhatSanPhamDto req)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });

            if (string.IsNullOrWhiteSpace(req.TenSanPham))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên sản phẩm không được để trống." });

            var loai = await _db.LoaiSanPhams.FindAsync(req.MaLoai);
            if (loai == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Loại sản phẩm không tồn tại." });


            // RÀNG BUỘC CHẶN BẬT: Bật kinh doanh nhưng Loại cha đang Ngừng
            if (req.TrangThai == 1 && loai.TrangThai == 0)
            {
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Không thể kích hoạt vì Loại sản phẩm cha đang ngừng kinh doanh." });
            }

            // RÀNG BUỘC TẮT DÂY CHUYỀN: Nếu tắt SP thì tắt SPCT
            if (sp.TrangThai == 1 && req.TrangThai == 0)
            {
                await _db.SanPhamChiTiets.Where(spct => spct.MaSp == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, (byte)0).SetProperty(p => p.NgayCapNhat, DateTime.Now));
            }

            sp.TenSp = req.TenSanPham.Trim();
            sp.MaLoai = req.MaLoai;
            sp.DonVi = req.DonVi.Trim();
            sp.MoTa = req.MoTa?.Trim();
            sp.TrangThai = req.TrangThai;
            sp.NgayCapNhat = DateTime.Now;

            string rootPath = _env.WebRootPath ?? Directory.GetCurrentDirectory();

            if (req.UrlHinhAnhs != null)
            {
                var oldHinhAnhs = await _db.SanPhamHinhAnhs.Where(h => h.MaSp == id).ToListAsync();

                // So sánh và xóa vật lý
                foreach (var oldImg in oldHinhAnhs)
                {
                    if (!req.UrlHinhAnhs.Contains(oldImg.DuongDan))
                    {
                        string fullPathToDelete = Path.Combine(rootPath, oldImg.DuongDan.Replace("/", "\\"));
                        if (System.IO.File.Exists(fullPathToDelete))
                        {
                            System.IO.File.Delete(fullPathToDelete);
                        }
                    }
                }

                _db.SanPhamHinhAnhs.RemoveRange(oldHinhAnhs);

                bool daSetAnhChinh = false;
                foreach (var path in req.UrlHinhAnhs)
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    string processedPath = ProcessLocalFile(rootPath, id, "HinhAnh", path);

                    var hinhAnh = new SanPhamHinhAnh
                    {
                        MaSp = id,
                        DuongDan = processedPath,
                        LaAnhChinh = !daSetAnhChinh,
                        NgayTao = DateTime.Now
                    };
                    _db.SanPhamHinhAnhs.Add(hinhAnh);
                    daSetAnhChinh = true;
                }
            }

            if (req.UrlThietKes != null)
            {
                var oldThietKes = await _db.SanPhamFileThietKes.Where(t => t.MaSp == id).ToListAsync();

                // So sánh và xóa vật lý
                foreach (var oldTk in oldThietKes)
                {
                    if (!req.UrlThietKes.Contains(oldTk.DuongDan))
                    {
                        string fullPathToDelete = Path.Combine(rootPath, oldTk.DuongDan.Replace("/", "\\"));
                        if (System.IO.File.Exists(fullPathToDelete))
                        {
                            System.IO.File.Delete(fullPathToDelete);
                        }
                    }
                }

                _db.SanPhamFileThietKes.RemoveRange(oldThietKes);

                foreach (var path in req.UrlThietKes)
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    string processedPath = ProcessLocalFile(rootPath, id, "ThietKe", path);

                    string fileName = Path.GetFileName(processedPath);
                    string ext = Path.GetExtension(fileName).ToLower().TrimStart('.');

                    var thietKe = new SanPhamFileThietKe
                    {
                        MaSp = id,
                        TenTaiLieu = fileName,
                        DuongDan = processedPath,
                        LoaiFile = ext,
                        NgayTao = DateTime.Now
                    };
                    _db.SanPhamFileThietKes.Add(thietKe);
                }
            }

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Cập nhật sản phẩm thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Xoa(string id)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });

            sp.TrangThai = 0;
            sp.NgayCapNhat = DateTime.Now;

            // Ngừng kinh doanh tất cả Sản phẩm Chi tiết thuộc Sản phẩm này
            await _db.SanPhamChiTiets
                .Where(spct => spct.MaSp == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.TrangThai, (byte)0)
                    .SetProperty(p => p.NgayCapNhat, DateTime.Now));

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh sản phẩm và toàn bộ Sản phẩm Chi tiết liên quan." });
        }

        private string ProcessLocalFile(string prefixRoot, string maSp, string subFolder, string sourcePath)
        {
            if (!System.IO.File.Exists(sourcePath))
            {
                return sourcePath;
            }

            string targetFolder = Path.Combine(prefixRoot, "FileSanPham", maSp, subFolder);
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            string originalFileName = Path.GetFileName(sourcePath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            string extension = Path.GetExtension(originalFileName);

            string fileName = originalFileName;
            string destFilePath = Path.Combine(targetFolder, fileName);
            int counter = 1;

            while (System.IO.File.Exists(destFilePath))
            {
                fileName = $"{fileNameWithoutExt}({counter}){extension}";
                destFilePath = Path.Combine(targetFolder, fileName);
                counter++;
            }

            System.IO.File.Copy(sourcePath, destFilePath, overwrite: true);

            string relativePath = Path.Combine("FileSanPham", maSp, subFolder, fileName).Replace("\\", "/");
            return relativePath;
        }
    }
}
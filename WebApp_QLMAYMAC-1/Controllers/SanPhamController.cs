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
    /// <summary>
    /// Request DTO for creating a product
    /// </summary>
    public class ThemSanPhamDto
    {
        public string TenSanPham { get; set; } = null!;
        public int MaLoai { get; set; }
        public string DonVi { get; set; } = "Cái";
        public string? MoTa { get; set; }
        public byte TrangThai { get; set; } = 1; // 0: Ngừng kinh doanh, 1: Đang kinh doanh
        
        // Supports passing the original files absolute/relative paths on disk
        public List<string> UrlHinhAnhs { get; set; } = new();
        public List<string> UrlThietKes { get; set; } = new();
    }

    /// <summary>
    /// Request DTO for updating a product
    /// </summary>
    public class CapNhatSanPhamDto
    {
        public string TenSanPham { get; set; } = null!;
        public int MaLoai { get; set; }
        public string DonVi { get; set; } = "Cái";
        public string? MoTa { get; set; }
        public byte TrangThai { get; set; } = 1;
        
        // Lists of original files absolute/relative paths on disk to update/add
        public List<string> UrlHinhAnhs { get; set; } = new();
        public List<string> UrlThietKes { get; set; } = new();
    }

    /// <summary>
    /// Quản lý Sản phẩm — Admin (Admin - Admin), Nhân viên (xem & tìm kiếm)
    /// </summary>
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

        // GET api/sanpham  — tất cả các User xem & tìm kiếm sản phẩm được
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

                // Map trước từ khóa cho cột Trạng Thái (byte)
                bool isDangKinhDoanh = "Đang kinh doanh".Contains(kw) || "đang".Contains(kw);
                bool isNgungKinhDoanh = "ngừng kinh doanh".Contains(kw) || "Đã ngừng kinh doanh".Contains(kw) || "ngừng".Contains(kw) || "ngung".Contains(kw);

                query = query.Where(sp =>
                    // 1. Tìm theo Mã Sản Phẩm
                    sp.MaSp.ToLower().Contains(kw) ||
                    // 2. Tìm theo Tên Sản Phẩm
                    sp.TenSp.ToLower().Contains(kw) ||
                    // 3. Tìm theo Đơn Vị
                    sp.DonVi.ToLower().Contains(kw) ||
                    // 4. Tìm theo Trạng thái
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

        // GET api/sanpham/{id} — hiện chi tiết mọi thông tin sản phẩm cả mô tả, hình, file thiết kế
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

        // POST api/sanpham — chỉ Admin (Admin - Admin) thực hiện được
        [HttpPost]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Them([FromBody] ThemSanPhamDto req)
        {
            if (string.IsNullOrWhiteSpace(req.TenSanPham))
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Tên sản phẩm không được để trống." });

            var loai = await _db.LoaiSanPhams.FindAsync(req.MaLoai);
            if (loai == null)
                return BadRequest(new ApiResponse { ThanhCong = false, ThongBao = "Loại sản phẩm không tồn tại." });

            // Sinh hoa mã sản phẩm (char(5) = 2 ký tự đầu là Mã loại + 3 ký tự sau là int tự tạo, tự tăng)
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

            // Xử lý nạp danh sách mảng hình ảnh gốc và đưa vào thư mục HinhAnh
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

            // Xử lý nạp danh sách file thiết kế gốc và đưa vào thư mục ThietKe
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
        /*{
  "tenSanPham": "Găng tay thể thao Nam",
  "maLoai": 4,
  "donVi": "Đôi",
  "moTa": "bám dính tốt",
  "trangThai": 1,
  "urlHinhAnhs": [
    "E:\\STU\\NAM IV\\HOC KI 2\\LUAN VAN TOT NGHIEP\\KHO FILE SAN PHAM\\Anh\\gang-tay-the-thao-nam.avif"
  ],
  "urlThietKes": [
    "E:\\STU\\NAM IV\\HOC KI 2\\LUAN VAN TOT NGHIEP\\KHO FILE SAN PHAM\\ThietKe\\gang-tay-the-thao-nam.pdf"
  ]
}*/

        // PUT api/sanpham/{id} — chỉ Admin sửa mọi thông tin trừ MaSanPham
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

            sp.TenSp = req.TenSanPham.Trim();
            sp.MaLoai = req.MaLoai;
            sp.DonVi = req.DonVi.Trim();
            sp.MoTa = req.MoTa?.Trim();
            sp.TrangThai = req.TrangThai;
            sp.NgayCapNhat = DateTime.Now;

            string rootPath = _env.WebRootPath ?? Directory.GetCurrentDirectory();

            // Cập nhật mảng hình ảnh mới vào phân mục HinhAnh (giữ lại các file đã có trong thư mục vật lý)
            if (req.UrlHinhAnhs != null)
            {
                var oldHinhAnhs = await _db.SanPhamHinhAnhs.Where(h => h.MaSp == id).ToListAsync();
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

            // Cập nhật file thiết kế mới vào phân mục ThietKe (giữ lại các file đã có trong thư mục vật lý)
            if (req.UrlThietKes != null)
            {
                var oldThietKes = await _db.SanPhamFileThietKes.Where(t => t.MaSp == id).ToListAsync();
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

        // DELETE api/sanpham/{id}  — Soft delete
        // Cascading: tự động ngừng kinh doanh tất cả Sản phẩm Chi tiết thuộc Sản phẩm này
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin - Admin")]
        public async Task<IActionResult> Xoa(string id)
        {
            var sp = await _db.SanPhams
                .Include(s => s.SanPhamChiTiets)
                .FirstOrDefaultAsync(s => s.MaSp == id);

            if (sp == null)
                return NotFound(new ApiResponse { ThanhCong = false, ThongBao = "Không tìm thấy sản phẩm." });

            sp.TrangThai = 0; // 0: Đã ngừng kinh doanh
            sp.NgayCapNhat = DateTime.Now;

            // Cascading: ngừng kinh doanh tất cả Sản phẩm Chi tiết thuộc Sản phẩm này
            foreach (var spct in sp.SanPhamChiTiets)
            {
                spct.TrangThai = 0;
                spct.NgayCapNhat = DateTime.Now;
            }

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { ThanhCong = true, ThongBao = "Đã ngừng kinh doanh sản phẩm và toàn bộ Sản phẩm Chi tiết liên quan." });
        }

        /// <summary>
        /// Helper xử lý copy file từ đường dẫn gốc và trả về relative url tương đối.
        /// Bảo toàn toàn bộ dữ liệu file đã có trước đó trong thư mục đích.
        /// </summary>
        private string ProcessLocalFile(string prefixRoot, string maSp, string subFolder, string sourcePath)
        {
            if (!System.IO.File.Exists(sourcePath))
            {
                // Nếu đường dẫn gốc không hợp lệ hoặc đã là relative path, giữ nguyên.
                return sourcePath;
            }

            // Tạo cấu trúc thư mục dạng wwwroot/FileSanPham/[MaSP]/[subFolder] (Ví dụ: wwwroot/FileSanPham/01002/HinhAnh)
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

            // Xử lý chống trùng tên file bằng cách tự động đánh số (1), (2)...
            while (System.IO.File.Exists(destFilePath))
            {
                fileName = $"{fileNameWithoutExt}({counter}){extension}";
                destFilePath = Path.Combine(targetFolder, fileName);
                counter++;
            }

            // Copy file vào thư mục đích
            System.IO.File.Copy(sourcePath, destFilePath, overwrite: true);

            // Tạo đường dẫn ảo lưu tương đối vào CSDL có kèm thư mục con (ví dụ: FileSanPham/01002/HinhAnh/filename.png)
            string relativePath = Path.Combine("FileSanPham", maSp, subFolder, fileName).Replace("\\", "/");
            return relativePath;
        }
    }
}

/*
{
  "tenSanPham": "Áo Khoác Hoodie Nam",
  "maLoai": 1,
  "donVi": "Cái",
  "moTa": "Áo khoác Hoodie co dãn",
  "trangThai": 0,
  "urlHinhAnhs": [
    "C:\\MayMac\\ao_hoodie_mat_truoc.jpg",
    "C:\\MayMac\\ao_hoodie_mat_sau.jpg",
    "C:\\MayMac\\ao_hoodie_chi_tiet.png"
  ],
  "urlThietKes": [
    "D:\\TaiLieu\\rap_ao_hoodie.dxf",
    "D:\\TaiLieu\\thong_so_ky_thuat.pdf"
  ]
}
*/
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanAnNhatBan.Models;
using System.Linq;

namespace QuanAnNhatBan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ==========================================
        // DASHBOARD
        // ==========================================
        public async Task<IActionResult> Dashboard()
        {
            decimal totalRevenue = await _context.DonHangs
                .Where(d => d.TrangThai != "Canceled")
                .SumAsync(d => d.TongTien);

            int totalOrders = await _context.DonHangs.CountAsync();
            int totalCustomers = await _context.KhachHangs.CountAsync();
            int pendingBookings = await _context.DatBanTruocs.CountAsync(d => d.TrangThai == "Pending");
            int activeOrders = await _context.DonHangs.CountAsync(d => d.TrangThai == "Preparing");
            int cookingDishes = await _context.ChiTietDonHangs.CountAsync(c => c.TrangThaiMon == "Preparing");
            decimal unpaidTotal = await _context.ThanhToans.Where(t => t.TrangThaiTT == "ChuaThanhToan").SumAsync(t => t.SoTien);

            var recentOrders = await _context.DonHangs
                .Include(d => d.KhachHang)
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .ToListAsync();

            var monthlyRevenue = await _context.DonHangs
                .Where(d => d.TrangThai != "Canceled")
                .GroupBy(d => d.NgayDat.Month)
                .Select(g => new { Month = g.Key, Revenue = g.Sum(d => d.TongTien) })
                .OrderBy(g => g.Month)
                .ToListAsync();

            var topDishes = await _context.ChiTietDonHangs
                .Include(c => c.MonAn)
                .GroupBy(c => c.MonAn!.TenMon)
                .Select(g => new { TenMon = g.Key, SoLuong = g.Sum(c => c.SoLuong) })
                .OrderByDescending(g => g.SoLuong)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.PendingBookings = pendingBookings;
            ViewBag.ActiveOrders = activeOrders;
            ViewBag.CookingDishes = cookingDishes;
            ViewBag.UnpaidTotal = unpaidTotal;
            ViewBag.RecentOrders = recentOrders;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.TopDishes = topDishes;

            return View();
        }

        // ==========================================
        // QUẢN LÝ MÓN ĂN
        // ==========================================
        public async Task<IActionResult> MonAn()
        {
            var listMonAn = await _context.MonAns.ToListAsync();
            return View(listMonAn);
        }

        [HttpGet]
        public IActionResult MonAnCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnCreate(MonAn monAn, IFormFile? imageFile, string? imageUrl)
        {
            if (ModelState.IsValid)
            {
                int nextId = 1;
                if (await _context.MonAns.AnyAsync())
                    nextId = await _context.MonAns.MaxAsync(m => m.MaMonAn) + 1;
                monAn.MaMonAn = nextId;

                // Xử lý ảnh: ưu tiên upload file, fallback URL
                monAn.HinhAnh = await HandleImageUpload(imageFile, imageUrl);

                _context.MonAns.Add(monAn);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Thêm món \"{monAn.TenMon}\" thành công!";
                return RedirectToAction(nameof(MonAn));
            }
            return View(monAn);
        }

        [HttpGet]
        public async Task<IActionResult> MonAnEdit(int id)
        {
            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn == null) return NotFound();
            return View(monAn);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnEdit(int id, MonAn monAn, IFormFile? imageFile, string? imageUrl)
        {
            if (id != monAn.MaMonAn) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    // Chỉ cập nhật ảnh nếu có thay đổi
                    var newImage = await HandleImageUpload(imageFile, imageUrl);
                    if (!string.IsNullOrEmpty(newImage)) monAn.HinhAnh = newImage;

                    _context.Update(monAn);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Cập nhật món \"{monAn.TenMon}\" thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.MonAns.AnyAsync(m => m.MaMonAn == monAn.MaMonAn)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(MonAn));
            }
            return View(monAn);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnDelete(int id)
        {
            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn != null)
            {
                bool isInUse = await _context.ChiTietDonHangs.AnyAsync(c => c.MaMonAn == id);
                if (isInUse)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa món \"{monAn.TenMon}\" vì đã có trong lịch sử đơn hàng!";
                    return RedirectToAction(nameof(MonAn));
                }
                _context.MonAns.Remove(monAn);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa món ăn thành công!";
            }
            return RedirectToAction(nameof(MonAn));
        }

        // ==========================================
        // QUẢN LÝ ĐƠN HÀNG
        // ==========================================
        public async Task<IActionResult> DonHang(string? statusFilter)
        {
            var query = _context.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(d => d.TrangThai == statusFilter);

            var listDonHang = await query.OrderByDescending(d => d.NgayDat).ToListAsync();
            ViewBag.CurrentFilter = statusFilter;
            return View(listDonHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var order = await _context.DonHangs.FindAsync(orderId);
            if (order == null) return NotFound();

            var validStatuses = new[] { "Pending", "Preparing", "Completed", "Canceled" };
            if (validStatuses.Contains(status))
            {
                order.TrangThai = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã cập nhật đơn #{orderId} → \"{status}\"!";
            }
            return RedirectToAction(nameof(DonHang));
        }

        // ==========================================
        // KITCHEN BOARD (Bảng bếp)
        // ==========================================
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> KitchenBoard()
        {
            var chiTiets = await _context.ChiTietDonHangs
                .Include(c => c.MonAn)
                .Include(c => c.DonHang)
                .Where(c => c.TrangThaiMon != "Served" && c.DonHang!.TrangThai != "Canceled")
                .OrderBy(c => c.DonHang!.NgayDat)
                .ToListAsync();

            return View(chiTiets);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateMonStatus(int maChiTiet, string trangThai)
        {
            var chiTiet = await _context.ChiTietDonHangs.FindAsync(maChiTiet);
            if (chiTiet == null) return NotFound();

            var validStatuses = new[] { "Pending", "Preparing", "Ready", "Served" };
            if (validStatuses.Contains(trangThai))
            {
                chiTiet.TrangThaiMon = trangThai;
                await _context.SaveChangesAsync();

                // Nếu tất cả món trong đơn đã "Served" → tự động cập nhật đơn hàng thành "Completed"
                var donHang = await _context.DonHangs
                    .Include(d => d.ChiTietDonHangs)
                    .FirstOrDefaultAsync(d => d.MaDonHang == chiTiet.MaDonHang);

                if (donHang != null && donHang.ChiTietDonHangs!.All(c => c.TrangThaiMon == "Served"))
                {
                    donHang.TrangThai = "Completed";
                    await _context.SaveChangesAsync();
                }
            }
            return Json(new { success = true, newStatus = trangThai });
        }

        // ==========================================
        // QUẢN LÝ ĐẶT BÀN TRƯỚC
        // ==========================================
        public async Task<IActionResult> DatBanTruocList()
        {
            var bookings = await _context.DatBanTruocs
                .Include(d => d.KhachHang)
                .OrderByDescending(d => d.NgayTao)
                .ToListAsync();
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetDatBan(int id)
        {
            var booking = await _context.DatBanTruocs.FindAsync(id);
            if (booking == null) return NotFound();
            booking.TrangThai = "Confirmed";
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xác nhận đặt bàn #{id} cho {booking.HoTen}!";
            return RedirectToAction(nameof(DatBanTruocList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TuChoiDatBan(int id)
        {
            var booking = await _context.DatBanTruocs.FindAsync(id);
            if (booking == null) return NotFound();
            booking.TrangThai = "Canceled";
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã từ chối lịch đặt bàn #{id}.";
            return RedirectToAction(nameof(DatBanTruocList));
        }

        // ==========================================
        // QUẢN LÝ THANH TOÁN
        // ==========================================
        public async Task<IActionResult> ThanhToanList(string? statusFilter)
        {
            var query = _context.ThanhToans
                .Include(t => t.DonHang!)
                    .ThenInclude(d => d.KhachHang)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(t => t.TrangThaiTT == statusFilter);

            var list = await query.OrderByDescending(t => t.NgayThanhToan).ToListAsync();
            ViewBag.CurrentFilter = statusFilter;
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanThanhToan(int maThanhToan, string phuongThuc)
        {
            var tt = await _context.ThanhToans.FindAsync(maThanhToan);
            if (tt == null) return NotFound();

            tt.TrangThaiTT = "DaThanhToan";
            tt.PhuongThuc = phuongThuc;
            tt.NgayThanhToan = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xác nhận thanh toán #{maThanhToan}!";
            return RedirectToAction(nameof(ThanhToanList));
        }

        // ==========================================
        // XEM ĐÁNH GIÁ
        // ==========================================
        public async Task<IActionResult> DanhGia()
        {
            var reviews = await _context.DanhGias
                .Include(d => d.KhachHang)
                .Include(d => d.MonAn)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();
            return View(reviews);
        }

        // ==========================================
        // DatBan cũ (giữ để tương thích)
        // ==========================================
        public async Task<IActionResult> DatBan()
        {
            var bookings = await _context.DatBanTruocs
                .Include(d => d.KhachHang)
                .OrderByDescending(d => d.NgayTao)
                .ToListAsync();
            return View("DatBanTruocList", bookings);
        }

        // ==========================================
        // HELPER: Upload ảnh
        // ==========================================
        private async Task<string?> HandleImageUpload(IFormFile? imageFile, string? imageUrl)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
                if (!allowedTypes.Contains(imageFile.ContentType))
                    return imageUrl; // fallback

                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "dishes");
                Directory.CreateDirectory(uploadsDir);

                var ext = Path.GetExtension(imageFile.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await imageFile.CopyToAsync(stream);

                return $"/uploads/dishes/{fileName}";
            }
            return string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl;
        }
    }
}

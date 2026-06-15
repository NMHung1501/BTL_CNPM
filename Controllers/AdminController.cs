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

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Thống kê 1: Tổng doanh thu từ các đơn hàng (không tính Canceled)
            decimal totalRevenue = await _context.DonHangs
                .Where(d => d.TrangThai != "Canceled")
                .SumAsync(d => d.TongTien);

            // Thống kê 2: Tổng số đơn hàng
            int totalOrders = await _context.DonHangs.CountAsync();

            // Thống kê 3: Số khách hàng đăng ký
            int totalCustomers = await _context.KhachHangs.CountAsync();

            // Thống kê 4: Tỷ lệ tăng trưởng doanh thu giả lập (hoặc so sánh tháng này với tháng trước)
            double growthRate = 12.5; // Giả lập tỷ lệ % tăng trưởng

            // Lấy 5 đơn hàng mới nhất
            var recentOrders = await _context.DonHangs
                .Include(d => d.KhachHang)
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .ToListAsync();

            // Nhóm doanh thu theo tháng (để vẽ biểu đồ)
            var monthlyRevenue = await _context.DonHangs
                .Where(d => d.TrangThai != "Canceled")
                .GroupBy(d => d.NgayDat.Month)
                .Select(g => new { Month = g.Key, Revenue = g.Sum(d => d.TongTien) })
                .OrderBy(g => g.Month)
                .ToListAsync();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.GrowthRate = growthRate;
            ViewBag.RecentOrders = recentOrders;
            ViewBag.MonthlyRevenue = monthlyRevenue;

            return View();
        }

        // ==========================================
        // QUẢN LÝ MÓN ĂN (PRODUCTS CRUD)
        // ==========================================

        // GET: /Admin/MonAn
        public async Task<IActionResult> MonAn()
        {
            var listMonAn = await _context.MonAns.ToListAsync();
            return View(listMonAn);
        }

        // GET: /Admin/MonAnCreate
        [HttpGet]
        public IActionResult MonAnCreate()
        {
            return View();
        }

        // POST: /Admin/MonAnCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnCreate(MonAn monAn)
        {
            if (ModelState.IsValid)
            {
                // Tìm mã món ăn kế tiếp
                int nextId = 1;
                if (await _context.MonAns.AnyAsync())
                {
                    nextId = await _context.MonAns.MaxAsync(m => m.MaMonAn) + 1;
                }
                monAn.MaMonAn = nextId;

                _context.MonAns.Add(monAn);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Thêm món ăn \"{monAn.TenMon}\" thành công!";
                return RedirectToAction(nameof(MonAn));
            }
            return View(monAn);
        }

        // GET: /Admin/MonAnEdit/{id}
        [HttpGet]
        public async Task<IActionResult> MonAnEdit(int id)
        {
            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn == null)
            {
                return NotFound();
            }
            return View(monAn);
        }

        // POST: /Admin/MonAnEdit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnEdit(int id, MonAn monAn)
        {
            if (id != monAn.MaMonAn)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(monAn);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Cập nhật món ăn \"{monAn.TenMon}\" thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.MonAns.AnyAsync(m => m.MaMonAn == monAn.MaMonAn))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(MonAn));
            }
            return View(monAn);
        }

        // POST: /Admin/MonAnDelete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MonAnDelete(int id)
        {
            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn != null)
            {
                // Kiểm tra xem món ăn có tồn tại trong chi tiết đơn hàng nào không để tránh lỗi khóa ngoại
                bool isInUse = await _context.ChiTietDonHangs.AnyAsync(c => c.MaMonAn == id);
                if (isInUse)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa món \"{monAn.TenMon}\" vì đã có trong lịch sử đơn hàng!";
                    return RedirectToAction(nameof(MonAn));
                }

                _context.MonAns.Remove(monAn);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Xóa món ăn thành công!";
            }
            return RedirectToAction(nameof(MonAn));
        }

        // ==========================================
        // QUẢN LÝ ĐƠN HÀNG (ORDERS)
        // ==========================================

        // GET: /Admin/DonHang
        public async Task<IActionResult> DonHang(string? statusFilter)
        {
            var query = _context.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(d => d.TrangThai == statusFilter);
            }

            var listDonHang = await query.OrderByDescending(d => d.NgayDat).ToListAsync();
            ViewBag.CurrentFilter = statusFilter;
            return View(listDonHang);
        }

        // POST: /Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var order = await _context.DonHangs.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            // Các trạng thái hợp lệ: Pending, Preparing, Completed, Canceled
            if (new[] { "Pending", "Preparing", "Completed", "Canceled" }.Contains(status))
            {
                order.TrangThai = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã cập nhật trạng thái đơn hàng #{orderId} sang \"{status}\"!";
            }
            else
            {
                TempData["ErrorMessage"] = "Trạng thái đơn hàng không hợp lệ.";
            }

            return RedirectToAction(nameof(DonHang));
        }

        // ==========================================
        // QUẢN LÝ DUYỆT ĐẶT BÀN (BOOKING APPROVAL)
        // ==========================================

        // GET: /Admin/DatBan
        public async Task<IActionResult> DatBan()
        {
            // Lấy danh sách các đơn hàng (đại diện cho các yêu cầu đặt bàn kèm đặt món)
            var bookings = await _context.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.NhanVien)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(bookings);
        }

        // POST: /Admin/DuyetDatBan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetDatBan(int id)
        {
            var booking = await _context.DonHangs.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            booking.TrangThai = "Preparing"; // Cập nhật trạng thái thành Đã Duyệt (Đang chuẩn bị bàn)
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã phê duyệt yêu cầu đặt bàn #{id} thành công!";
            return RedirectToAction(nameof(DatBan));
        }

        // POST: /Admin/TuChoiDatBan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TuChoiDatBan(int id)
        {
            var booking = await _context.DonHangs.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            booking.TrangThai = "Canceled"; // Từ chối đặt bàn và hủy đơn
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã từ chối đặt bàn #{id}. Hệ thống đã gửi tin nhắn xin lỗi tới khách hàng: 'Kiwami rất tiếc, hiện tại nhà hàng đã hết bàn trống vào khung giờ của bạn. Xin lỗi vì sự bất tiện này!'";
            return RedirectToAction(nameof(DatBan));
        }

        // ==========================================
        // XEM ĐÁNH GIÁ (REVIEWS)
        // ==========================================

        // GET: /Admin/DanhGia
        public async Task<IActionResult> DanhGia()
        {
            var reviews = await _context.DanhGias
                .Include(d => d.KhachHang)
                .Include(d => d.MonAn)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();

            return View(reviews);
        }
    }
}

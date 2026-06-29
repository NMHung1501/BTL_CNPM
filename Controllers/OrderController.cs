using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanAnNhatBan.Models;
using System.Security.Claims;

namespace QuanAnNhatBan.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public OrderController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Order/Index (Xem Menu)
        public async Task<IActionResult> Index(string? category)
        {
            var menuItems = await _context.MonAns.ToListAsync();
            var categories = menuItems.Select(m => m.PhanLoai).Distinct().OrderBy(c => c).ToList();

            var filtered = string.IsNullOrEmpty(category)
                ? menuItems
                : menuItems.Where(m => m.PhanLoai == category).ToList();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;
            return View(filtered);
        }

        // GET: /Order/Checkout
        [Authorize]
        public async Task<IActionResult> Checkout(string selectedItems)
        {
            var activePromotions = await _context.KhuyenMais
                .Where(k => k.TrangThai == true && k.NgayBatDau <= DateTime.Now && k.NgayKetThuc >= DateTime.Now)
                .ToListAsync();

            ViewBag.Promotions = activePromotions;
            ViewBag.SelectedItemsJson = selectedItems;
            return View();
        }

        // POST: /Order/SubmitOrder
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitOrder(
            string itemsJson,
            string? voucherCode,
            int? soBan,
            string loaiDon = "TaiCho",
            string? ghiChuDon = null)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int accountId))
                return RedirectToAction("Login", "Account");

            var account = await _context.TaiKhoans
                .Include(t => t.KhachHang)
                .FirstOrDefaultAsync(t => t.MaTaiKhoan == accountId);

            if (account == null || account.MaKhachHang == null)
                return BadRequest("Không tìm thấy thông tin khách hàng.");

            if (string.IsNullOrEmpty(itemsJson))
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            var orderDetails = new List<ChiTietDonHang>();
            decimal originalTotal = 0;

            try
            {
                // Parse format: "maMonAn_soLuong_ghiChu|maMonAn_soLuong_ghiChu"
                var itemParts = itemsJson.Split('|', StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in itemParts)
                {
                    var subParts = part.Split('_', 3);
                    if (subParts.Length >= 2 && int.TryParse(subParts[0], out int monAnId) && int.TryParse(subParts[1], out int qty))
                    {
                        var monAn = await _context.MonAns.FindAsync(monAnId);
                        if (monAn != null)
                        {
                            originalTotal += monAn.Gia * qty;
                            orderDetails.Add(new ChiTietDonHang
                            {
                                MaMonAn = monAnId,
                                SoLuong = qty,
                                DonGia = monAn.Gia,
                                GhiChu = subParts.Length > 2 ? subParts[2] : null,
                                TrangThaiMon = "Pending"
                            });
                        }
                    }
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "Giỏ hàng không đúng định dạng!";
                return RedirectToAction("Index");
            }

            if (!orderDetails.Any())
            {
                TempData["ErrorMessage"] = "Không thể tạo đơn hàng với giỏ hàng rỗng.";
                return RedirectToAction("Index");
            }

            // Áp dụng Khuyến mại
            int? khuyenMaiId = null;
            decimal discount = 0;
            if (!string.IsNullOrEmpty(voucherCode))
            {
                var promotion = await _context.KhuyenMais
                    .FirstOrDefaultAsync(k => k.MaGiamGia == voucherCode && k.TrangThai == true
                        && k.NgayBatDau <= DateTime.Now && k.NgayKetThuc >= DateTime.Now);

                if (promotion != null)
                {
                    khuyenMaiId = promotion.MaKhuyenMai;
                    discount = promotion.PhanTramGiam > 0
                        ? originalTotal * (promotion.PhanTramGiam / 100)
                        : promotion.SoTienGiam;
                }
            }

            decimal finalTotal = Math.Max(originalTotal - discount, 0);

            var activeStaff = await _context.NhanViens.FirstOrDefaultAsync();
            int staffId = activeStaff?.MaNhanVien ?? 1;

            int nextOrderId = await _context.DonHangs.AnyAsync()
                ? await _context.DonHangs.MaxAsync(d => d.MaDonHang) + 1 : 1;

            var newOrder = new DonHang
            {
                MaDonHang = nextOrderId,
                MaKhachHang = account.MaKhachHang.Value,
                MaNhanVien = staffId,
                MaKhuyenMai = khuyenMaiId,
                NgayDat = DateTime.Now,
                TongTien = finalTotal,
                TrangThai = "Pending",
                SoBan = (loaiDon == "TaiCho") ? soBan : null,
                LoaiDon = loaiDon,
                GhiChuDon = ghiChuDon
            };
            _context.DonHangs.Add(newOrder);

            int nextDetailId = await _context.ChiTietDonHangs.AnyAsync()
                ? await _context.ChiTietDonHangs.MaxAsync(c => c.MaChiTiet) + 1 : 1;

            foreach (var detail in orderDetails)
            {
                detail.MaChiTiet = nextDetailId++;
                detail.MaDonHang = newOrder.MaDonHang;
                _context.ChiTietDonHangs.Add(detail);
            }

            // Tự động tạo bản ghi ThanhToan (trạng thái chưa thanh toán)
            var thanhToan = new ThanhToan
            {
                MaDonHang = newOrder.MaDonHang,
                PhuongThuc = "TienMat",
                SoTien = finalTotal,
                NgayThanhToan = DateTime.Now,
                TrangThaiTT = "ChuaThanhToan"
            };
            _context.ThanhToans.Add(thanhToan);

            await _context.SaveChangesAsync();

            string loaiDonText = loaiDon == "TaiCho" ? $"Bàn {soBan}" : (loaiDon == "MangVe" ? "Mang về" : "Giao hàng");
            TempData["SuccessMessage"] = $"Đặt món thành công! Mã đơn hàng #{newOrder.MaDonHang} – {loaiDonText}.";
            return RedirectToAction("OrderSuccess", new { orderId = newOrder.MaDonHang });
        }

        // GET: /Order/OrderSuccess
        [Authorize]
        public async Task<IActionResult> OrderSuccess(int orderId)
        {
            var order = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs!)
                    .ThenInclude(c => c.MonAn)
                .Include(d => d.KhuyenMai)
                .FirstOrDefaultAsync(d => d.MaDonHang == orderId);

            if (order == null) return NotFound();
            return View(order);
        }

        // GET: /Order/DatBan
        public IActionResult DatBan()
        {
            return View();
        }

        // POST: /Order/DatBan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatBan(
            string hoTen, string soDienThoai,
            DateTime ngayDen, string gioUuTien,
            int soNguoi, string? ghiChu)
        {
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(soDienThoai))
            {
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin.";
                return View();
            }

            // Lấy MaKhachHang nếu user đang đăng nhập
            int? maKhachHang = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out int accountId))
                {
                    var acc = await _context.TaiKhoans.FindAsync(accountId);
                    maKhachHang = acc?.MaKhachHang;
                }
            }

            var datBan = new DatBanTruoc
            {
                HoTen = hoTen,
                SoDienThoai = soDienThoai,
                NgayDen = ngayDen,
                GioUuTien = gioUuTien,
                SoNguoi = soNguoi,
                GhiChu = ghiChu,
                TrangThai = "Pending",
                NgayTao = DateTime.Now,
                MaKhachHang = maKhachHang
            };

            _context.DatBanTruocs.Add(datBan);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đặt bàn thành công! Chúng tôi sẽ xác nhận lịch hẹn vào ngày {ngayDen:dd/MM/yyyy} lúc {gioUuTien}. Vui lòng giữ điện thoại.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Order/MyOrders
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int accountId))
                return RedirectToAction("Login", "Account");

            var account = await _context.TaiKhoans.FindAsync(accountId);
            if (account?.MaKhachHang == null) return RedirectToAction("Index", "Home");

            var orders = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs!)
                    .ThenInclude(c => c.MonAn)
                .Include(d => d.KhuyenMai)
                .Where(d => d.MaKhachHang == account.MaKhachHang)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(orders);
        }
    }
}

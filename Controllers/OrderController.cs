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

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Order/Index (Xem Menu tự do)
        public async Task<IActionResult> Index()
        {
            var menuItems = await _context.MonAns.ToListAsync();
            // Cung cấp hình ảnh giả lập nếu dữ liệu DB trống
            foreach (var item in menuItems)
            {
                if (string.IsNullOrEmpty(item.HinhAnh))
                {
                    item.HinhAnh = GetMockImageForDish(item.MaMonAn);
                }
            }

            ViewBag.Categories = menuItems.Select(m => m.PhanLoai).Distinct().ToList();
            return View(menuItems);
        }

        // GET: /Order/Checkout (Trang đặt bàn và đặt món - Yêu cầu Đăng nhập)
        [Authorize]
        public async Task<IActionResult> Checkout(string selectedItems)
        {
            // selectedItems dạng JSON hoặc chuỗi parse: "[{id: 1, qty: 2}, {id: 2, qty: 1}]"
            // Ta lấy thông tin khuyến mãi đang hoạt động để khách hàng chọn
            var activePromotions = await _context.KhuyenMais
                .Where(k => k.TrangThai == true && k.NgayBatDau <= DateTime.Now && k.NgayKetThuc >= DateTime.Now)
                .ToListAsync();

            ViewBag.Promotions = activePromotions;
            ViewBag.SelectedItemsJson = selectedItems;

            return View();
        }

        // POST: /Order/SubmitOrder (Xử lý lưu đơn hàng - Yêu cầu Đăng nhập)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitOrder(string itemsJson, string? voucherCode)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int accountId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin khách hàng từ tài khoản
            var account = await _context.TaiKhoans
                .Include(t => t.KhachHang)
                .FirstOrDefaultAsync(t => t.MaTaiKhoan == accountId);

            if (account == null || account.MaKhachHang == null)
            {
                return BadRequest("Không tìm thấy thông tin khách hàng hợp lệ.");
            }

            // Giải mã giỏ hàng (Để minh họa đơn giản, giả lập lấy dữ liệu từ Client gửi lên)
            // Giả lập danh sách món được chọn từ Client: List<{MaMonAn, SoLuong}>
            // Cấu trúc: MaMonAn_SoLuong|MaMonAn_SoLuong
            if (string.IsNullOrEmpty(itemsJson))
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            var orderDetails = new List<ChiTietDonHang>();
            decimal originalTotal = 0;

            try
            {
                var itemParts = itemsJson.Split('|', StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in itemParts)
                {
                    var subParts = part.Split('_');
                    if (subParts.Length == 2 && int.TryParse(subParts[0], out int monAnId) && int.TryParse(subParts[1], out int qty))
                    {
                        var monAn = await _context.MonAns.FindAsync(monAnId);
                        if (monAn != null)
                        {
                            originalTotal += monAn.Gia * qty;
                            orderDetails.Add(new ChiTietDonHang
                            {
                                MaMonAn = monAnId,
                                SoLuong = qty,
                                DonGia = monAn.Gia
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

            // 1. Áp dụng Khuyến mại
            int? khuyenMaiId = null;
            decimal discount = 0;
            if (!string.IsNullOrEmpty(voucherCode))
            {
                var promotion = await _context.KhuyenMais
                    .FirstOrDefaultAsync(k => k.MaGiamGia == voucherCode && k.TrangThai == true && k.NgayBatDau <= DateTime.Now && k.NgayKetThuc >= DateTime.Now);

                if (promotion != null)
                {
                    khuyenMaiId = promotion.MaKhuyenMai;
                    if (promotion.PhanTramGiam > 0)
                    {
                        discount = originalTotal * (promotion.PhanTramGiam / 100);
                    }
                    else if (promotion.SoTienGiam > 0)
                    {
                        discount = promotion.SoTienGiam;
                    }
                }
            }

            decimal finalTotal = Math.Max(originalTotal - discount, 0);

            // 2. Chọn nhân viên phục vụ ngẫu nhiên/hoặc nhân viên online để nhận đơn (MaNhanVien là NOT NULL)
            var activeStaff = await _context.NhanViens.FirstOrDefaultAsync();
            int staffId = activeStaff?.MaNhanVien ?? 1; // Mặc định là nhân viên số 1 nếu trống

            // 3. Tạo Đơn Hàng mới
            int nextOrderId = 1;
            if (await _context.DonHangs.AnyAsync())
            {
                nextOrderId = await _context.DonHangs.MaxAsync(d => d.MaDonHang) + 1;
            }

            var newOrder = new DonHang
            {
                MaDonHang = nextOrderId,
                MaKhachHang = account.MaKhachHang.Value,
                MaNhanVien = staffId,
                MaKhuyenMai = khuyenMaiId,
                NgayDat = DateTime.Now,
                TongTien = finalTotal,
                TrangThai = "Pending" // Chờ duyệt
            };

            _context.DonHangs.Add(newOrder);

            // 4. Lưu Chi Tiết Đơn Hàng
            int nextDetailId = 1;
            if (await _context.ChiTietDonHangs.AnyAsync())
            {
                nextDetailId = await _context.ChiTietDonHangs.MaxAsync(c => c.MaChiTiet) + 1;
            }

            foreach (var detail in orderDetails)
            {
                detail.MaChiTiet = nextDetailId++;
                detail.MaDonHang = newOrder.MaDonHang;
                _context.ChiTietDonHangs.Add(detail);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đặt món thành công! Mã đơn hàng của bạn là #{newOrder.MaDonHang}.";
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

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        private string GetMockImageForDish(int maMonAn)
        {
            return maMonAn switch
            {
                1 => "/images/sushi-sake.png",
                2 => "/images/sushi-maguro.png",
                3 => "/images/sushi-unagi.png",
                4 => "/images/sushi-toro.png",
                5 => "/images/sashimi-salmon.png",
                6 => "/images/sashimi-tako.png",
                7 => "/images/sashimi-sodo.png",
                8 => "/images/sashimi-combo.png",
                9 => "/images/california-roll.png",
                10 => "/images/tempura-roll.png",
                11 => "/images/ramen.png",
                _ => "/images/sushi-generic.png"
            };
        }
    }
}

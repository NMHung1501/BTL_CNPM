using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanAnNhatBan.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace QuanAnNhatBan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            // Lấy 4 món ăn làm signature để hiển thị trên slider 3D
            var signatureDishes = await _context.MonAns
                .Take(4)
                .ToListAsync();

            // Nếu DB chưa có ảnh và mô tả do schema mặc định cũ, gán giả lập thông tin cho slider 3D
            foreach (var item in signatureDishes)
            {
                if (string.IsNullOrEmpty(item.HinhAnh))
                {
                    item.HinhAnh = GetMockImageForDish(item.MaMonAn);
                }
                if (string.IsNullOrEmpty(item.MoTa))
                {
                    item.MoTa = GetMockDescForDish(item.MaMonAn);
                }
            }

            // Lấy toàn bộ món ăn để phục vụ khách hàng chọn đánh giá ở phần dưới trang
            var allDishes = await _context.MonAns.ToListAsync();
            ViewBag.AllDishes = allDishes;

            // Lấy toàn bộ đánh giá để hiển thị (mặc định hiện 6 cái đầu, có nút bấm xem thêm tất cả)
            var allReviews = await _context.DanhGias
                .Include(d => d.KhachHang)
                .Include(d => d.MonAn)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();
            ViewBag.AllReviews = allReviews;

            return View(signatureDishes);
        }

        // POST: /Home/SubmitReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitReview(int MaMonAn, int DiemSo, string? BinhLuan)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để gửi đánh giá.";
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int accountId))
            {
                TempData["ErrorMessage"] = "Tài khoản không hợp lệ.";
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin khách hàng từ tài khoản
            var account = await _context.TaiKhoans
                .Include(t => t.KhachHang)
                .FirstOrDefaultAsync(t => t.MaTaiKhoan == accountId);

            if (account == null || account.MaKhachHang == null)
            {
                TempData["ErrorMessage"] = "Bạn cần cập nhật thông tin khách hàng trước khi đánh giá.";
                return RedirectToAction("Index");
            }

            // Sinh mã đánh giá tự động (Max + 1)
            int nextReviewId = 1;
            if (await _context.DanhGias.AnyAsync())
            {
                nextReviewId = await _context.DanhGias.MaxAsync(d => d.MaDanhGia) + 1;
            }

            var danhGia = new DanhGia
            {
                MaDanhGia = nextReviewId,
                MaKhachHang = account.MaKhachHang.Value,
                MaMonAn = MaMonAn,
                DiemSo = DiemSo,
                BinhLuan = BinhLuan,
                NgayDanhGia = DateTime.Now
            };

            _context.DanhGias.Add(danhGia);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi thành công! Cảm ơn bạn đã đóng góp ý kiến.";
            return RedirectToAction("Index");
        }

        private string GetMockImageForDish(int maMonAn)
        {
            return maMonAn switch
            {
                1 => "/images/sushi-sake.png",
                2 => "/images/sushi-maguro.png",
                3 => "/images/sushi-unagi.png",
                5 => "/images/sashimi-salmon.png",
                8 => "/images/sashimi-combo.png",
                11 => "/images/ramen.png",
                _ => "/images/sushi-generic.png"
            };
        }

        private string GetMockDescForDish(int maMonAn)
        {
            return maMonAn switch
            {
                1 => "Lát cá hồi tươi mọng nước, đặt trên cơm sushi giấm ngọt dịu thơm nồng hảo hạng.",
                2 => "Cá ngừ đại dương đỏ sẫm giòn ngọt, chứa đựng sự tinh tế tuyệt hảo của đại dương.",
                3 => "Lươn nướng sốt Kabayaki Nhật Bản đậm đà, thơm lừng vị khói ấm nồng đặc sắc.",
                5 => "Món Sashimi chuẩn mực với từng thớ thịt cá hồi béo ngậy, giữ trọn vị tươi nguyên bản.",
                11 => "Nước dùng Tonkotsu hầm từ xương heo suốt 12 tiếng, béo ngậy ăn kèm sợi mì dai dai giòn giòn.",
                _ => "Hương vị ẩm thực truyền thống cao cấp được chuẩn bị bởi bếp trưởng hàng đầu Nhật Bản."
            };
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

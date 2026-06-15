using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanAnNhatBan.Models;

namespace QuanAnNhatBan.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập và mật khẩu không được để trống.");
                return View();
            }

            // Tìm tài khoản kèm thông tin liên quan
            var account = await _context.TaiKhoans
                .Include(t => t.NhanVien)
                .Include(t => t.KhachHang)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username && t.TrangThai == true);

            // Kiểm tra mật khẩu (trong bài tập lớn, so sánh trực tiếp hoặc mã hóa SHA256)
            // Lưu ý: SQL script mẫu insert mật khẩu thô '12345' để test, ta hỗ trợ so sánh trực tiếp cho dữ liệu test mẫu.
            if (account == null || account.MatKhau != password)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác.");
                return View();
            }

            // Lấy tên hiển thị
            string displayName = account.VaiTro == "Customer" 
                ? (account.KhachHang?.HoTen ?? account.TenDangNhap)
                : (account.NhanVien?.HoTen ?? account.TenDangNhap);

            // Tạo Claims để lưu trạng thái đăng nhập
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.MaTaiKhoan.ToString()),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Role, account.VaiTro)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Điều hướng người dùng
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                // Phòng ngừa lỗi 405 khi redirect GET vào một action chỉ nhận POST
                if (returnUrl.Contains("SubmitOrder"))
                {
                    return RedirectToAction("Index", "Order");
                }
                return Redirect(returnUrl);
            }

            if (account.VaiTro == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullName, string phone, string username, string password)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || 
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Tất cả các thông tin đều bắt buộc.");
                return View();
            }

            // Kiểm tra tên đăng nhập đã tồn tại chưa
            var existAccount = await _context.TaiKhoans.AnyAsync(t => t.TenDangNhap == username);
            if (existAccount)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập đã được sử dụng.");
                return View();
            }

            // 1. Tạo Khách Hàng mới
            // Lấy ID Khách hàng lớn nhất hiện tại + 1
            int nextCustomerId = 1;
            if (await _context.KhachHangs.AnyAsync())
            {
                nextCustomerId = await _context.KhachHangs.MaxAsync(k => k.MaKhachHang) + 1;
            }

            var customer = new KhachHang
            {
                MaKhachHang = nextCustomerId,
                HoTen = fullName,
                SoDienThoai = phone
            };
            _context.KhachHangs.Add(customer);

            // 2. Tạo Tài Khoản tương ứng
            int nextAccountId = 1;
            if (await _context.TaiKhoans.AnyAsync())
            {
                nextAccountId = await _context.TaiKhoans.MaxAsync(t => t.MaTaiKhoan) + 1;
            }

            var account = new TaiKhoan
            {
                MaTaiKhoan = nextAccountId,
                TenDangNhap = username,
                MatKhau = password, // Trong thực tế nên băm (hash)
                VaiTro = "Customer",
                TrangThai = true,
                MaKhachHang = customer.MaKhachHang,
                MaNhanVien = null // Khách hàng không có mã nhân viên
            };
            _context.TaiKhoans.Add(account);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Hãy đăng nhập.";
            return RedirectToAction("Login");
        }

        // GET: /Account/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}

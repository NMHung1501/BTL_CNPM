using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace QuanAnNhatBan.Models
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Kiểm tra xem database đã có dữ liệu chưa
            if (context.NhanViens.Any() || context.MonAns.Any())
            {
                return;   // Đã có dữ liệu thì không thêm nữa
            }

            var nhanViens = new NhanVien[]
            {
                new NhanVien { MaNhanVien = 1, HoTen = "Nguyễn Văn Admin", ViTri = "Quản lý" },
                new NhanVien { MaNhanVien = 2, HoTen = "Trần Thị Nhân Viên", ViTri = "Phục vụ" }
            };
            foreach (NhanVien s in nhanViens)
            {
                context.NhanViens.Add(s);
            }
            context.SaveChanges();

            var khachHangs = new KhachHang[]
            {
                new KhachHang { MaKhachHang = 1, HoTen = "Khách Hàng VIP", SoDienThoai = "0123456789" },
                new KhachHang { MaKhachHang = 2, HoTen = "Khách Hàng Thường", SoDienThoai = "0987654321" }
            };
            foreach (KhachHang k in khachHangs)
            {
                context.KhachHangs.Add(k);
            }
            context.SaveChanges();

            var taiKhoans = new TaiKhoan[]
            {
                // Mật khẩu để tạm dạng thô (plain text) cho việc demo. Thực tế cần dùng PasswordHasher
                new TaiKhoan { MaTaiKhoan = 1, TenDangNhap = "admin", MatKhau = "123456", VaiTro = "Admin", TrangThai = true, MaNhanVien = 1 },
                new TaiKhoan { MaTaiKhoan = 2, TenDangNhap = "nhanvien", MatKhau = "123456", VaiTro = "Staff", TrangThai = true, MaNhanVien = 2 },
                new TaiKhoan { MaTaiKhoan = 3, TenDangNhap = "khachhang", MatKhau = "123456", VaiTro = "Customer", TrangThai = true, MaKhachHang = 1 }
            };
            foreach (TaiKhoan t in taiKhoans)
            {
                context.TaiKhoans.Add(t);
            }
            context.SaveChanges();

            var monAns = new MonAn[]
            {
                new MonAn { MaMonAn = 1, TenMon = "Sushi Cá Hồi", PhanLoai = "Sushi", Gia = 150000, MoTa = "Sushi cá hồi tươi nhập khẩu, cơm Nhật nấu chín tới", HinhAnh = "/images/dishes/sushi-salmon.png" },
                new MonAn { MaMonAn = 2, TenMon = "Sashimi Cá Hồi", PhanLoai = "Sashimi", Gia = 250000, MoTa = "Sashimi bụng cá hồi Nauy thượng hạng, béo ngậy", HinhAnh = "/images/dishes/sashimi-platter.png" },
                new MonAn { MaMonAn = 3, TenMon = "Ramen Tonkotsu", PhanLoai = "Mì", Gia = 145000, MoTa = "Mì ramen nước dùng xương heo hầm 12 tiếng", HinhAnh = "/images/dishes/ramen-tonkotsu.png" },
                new MonAn { MaMonAn = 4, TenMon = "California Roll", PhanLoai = "Maki", Gia = 120000, MoTa = "Cuộn california với bơ, dưa leo và cua tươi", HinhAnh = "/images/dishes/california-roll.png" },
                new MonAn { MaMonAn = 5, TenMon = "Tempura Tôm", PhanLoai = "Chiên - Nướng", Gia = 145000, MoTa = "5 con tôm sú chiên giòn bột tempura, chấm sốt tentsuyu", HinhAnh = "/images/dishes/tempura-shrimp.png" },
                new MonAn { MaMonAn = 6, TenMon = "Wagyu Nướng", PhanLoai = "Chiên - Nướng", Gia = 350000, MoTa = "Thịt bò Wagyu A5 nướng đá nóng, trình bày cao cấp", HinhAnh = "/images/dishes/wagyu-beef.png" },
                new MonAn { MaMonAn = 7, TenMon = "Gyoza", PhanLoai = "Khai vị", Gia = 95000, MoTa = "Há cảo áp chảo vỏ giòn, nhân thịt heo và cải thảo", HinhAnh = "/images/dishes/gyoza.png" },
                new MonAn { MaMonAn = 8, TenMon = "Udon Hải Sản", PhanLoai = "Mì", Gia = 150000, MoTa = "Mì udon sợi dày với tôm, mực và ngao tươi", HinhAnh = "/images/dishes/udon-seafood.png" },
                new MonAn { MaMonAn = 9, TenMon = "Matcha Latte", PhanLoai = "Đồ uống", Gia = 65000, MoTa = "Matcha latte dùng bột matcha Nhật xay thủ công", HinhAnh = "/images/dishes/matcha-drinks.png" },
                new MonAn { MaMonAn = 10, TenMon = "Sake Nóng", PhanLoai = "Rượu - Bia", Gia = 380000, MoTa = "Rượu sake Nhật Bản cao cấp phục vụ nóng truyền thống", HinhAnh = "/images/dishes/sake-beer.png" },
                new MonAn { MaMonAn = 11, TenMon = "Mochi Kem", PhanLoai = "Tráng miệng", Gia = 60000, MoTa = "Mochi kem nhân matcha và dâu tây Nhật Bản", HinhAnh = "/images/dishes/mochi-dessert.png" },
            };
            foreach (MonAn m in monAns)
            {
                context.MonAns.Add(m);
            }
            context.SaveChanges();

        }
    }
}

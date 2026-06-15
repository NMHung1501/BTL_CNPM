# HƯỚNG DẪN CÀI ĐẶT & TRIỂN KHAI HỆ THỐNG
## WEBSITE NHÀ HÀNG NHẬT BẢN CAO CẤP "KIWAMI" (MÔ HÌNH MVC & THREE.JS 3D)

Tài liệu này hướng dẫn chi tiết cách thiết lập, cấu hình cơ sở dữ liệu và vận hành hệ thống Website Nhà hàng Nhật Bản cao cấp được xây dựng trên nền tảng **ASP.NET Core MVC (C#)** kết nối **SQL Server Database** bằng **Entity Framework Core**, tích hợp đồ họa **Three.js** và chuyển động **GSAP**.

---

## 1. CẤU TRÚC THƯ MỤC HỆ THỐNG (MVC PATTERN)

Mã nguồn được tổ chức theo cấu trúc chuẩn của dự án ASP.NET Core MVC để dễ bảo trì và mở rộng:

```text
BTL/
├── Models/                     # [M] - Quản lý Dữ liệu & Entity Framework mapping
│   ├── NhanVien.cs             # Ánh xạ bảng NhanVien
│   ├── KhachHang.cs            # Ánh xạ bảng KhachHang
│   ├── MonAn.cs                # Ánh xạ bảng MonAn (Thực đơn / Sản phẩm)
│   ├── KhuyenMai.cs            # Ánh xạ bảng KhuyenMai
│   ├── DonHang.cs              # Ánh xạ bảng DonHang
│   ├── ChiTietDonHang.cs       # Ánh xạ bảng ChiTietDonHang
│   ├── TaiKhoan.cs             # Ánh xạ bảng TaiKhoan (Xác thực phân quyền)
│   ├── DanhGia.cs              # Ánh xạ bảng DanhGia
│   └── ApplicationDbContext.cs # DbContext cấu hình Fluent API kết nối SQL Server
│
├── Controllers/                # [C] - Xử lý Logic nghiệp vụ & Điều hướng
│   ├── HomeController.cs       # Điều hướng Landing Page 3D (Khách vãng lai)
│   ├── AccountController.cs    # Đăng nhập, đăng ký, xác thực phân quyền
│   ├── OrderController.cs      # Luồng đặt món (Menu, Giỏ hàng, Đặt bàn) [Authorize]
│   └── AdminController.cs      # Quản trị Admin (Dashboard, KPI, CRUD Món, Đơn) [Authorize(Roles = "Admin")]
│
├── Views/                      # [V] - Giao diện người dùng (Razor Pages)
│   ├── Shared/
│   │   └── _Layout.cshtml      # Layout chung (Nhúng Tailwind CSS, GSAP, Three.js)
│   ├── Home/
│   │   └── Index.cshtml        # Landing Page 3D tích hợp Three.js, GSAP & Particles khói
│   ├── Account/
│   │   ├── Login.cshtml        # Trang Đăng nhập Dark Luxury
│   │   └── Register.cshtml     # Trang Đăng ký khách hàng Dark Luxury
│   ├── Order/
│   │   ├── Index.cshtml        # Thực đơn chọn món & Quản lý giỏ hàng LocalStorage
│   │   └── OrderSuccess.cshtml # Hóa đơn chi tiết sau khi đặt món thành công
│   └── Admin/
│       ├── Dashboard.cshtml    # Dashboard Admin (KPIs, Biểu đồ Chart.js thống kê doanh thu)
│       ├── MonAn.cshtml        # Danh sách món ăn CRUD
│       ├── MonAnCreate.cshtml  # Thêm món ăn mới
│       ├── MonAnEdit.cshtml    # Sửa món ăn
│       └── DonHang.cshtml      # Quản lý & Cập nhật trạng thái Đơn hàng
│
├── appsettings.json            # File cấu hình Connection String kết nối SQL Server
├── Program.cs                  # File hạt nhân (Cấu hình Cookie Auth, DI DbContext, Routing)
└── QuanAnNhatBan.csproj        # File quản lý thư viện NuGet dependencies
```

---

## 2. KIẾN TRÚC & CƠ CHẾ HOẠT ĐỘNG CHÍNH

### A. Tích Hợp Three.js 3D & GSAP (Phần View Khách Hàng)
Tại file [Index.cshtml](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/Views/Home/Index.cshtml), đồ họa 3D được hiển thị thông qua thẻ `<canvas id="webgl-canvas">` chạy nền:
- **Tạo lập thế giới 3D**: Sử dụng `THREE.Scene` cùng ánh sáng vàng ấm (`PointLight`) giả lập đèn lồng giấy Nhật Bản và sương mù nhẹ (`THREE.FogExp2`) tạo phong cách điện ảnh (cinematic).
- **Vật thể 3D**: Được vẽ bằng toán học hình khối chi tiết (đĩa đá phiến đen nhám, cuộn sushi, lá rong biển Norri, lát cá hồi vân sọc cam tươi và phông nền núi Phú Sĩ mờ ảo phía xa).
- **Khói Steam Animation**: Được giả lập bằng hệ thống hạt **Particle System** chuyển động hướng lên trên bề mặt đĩa sushi kết hợp hiệu ứng bụi bụi vàng ấm bay chậm rãi trong không khí.
- **Scroll Parallax (GSAP)**: Liên kết với `ScrollTrigger`. Khi người dùng cuộn chuột, camera sẽ di chuyển từ từ quanh vật thể 3D, phóng to hoặc thu nhỏ mượt mà theo từng phân cảnh (Hero -> Giới thiệu -> Không gian -> Thực đơn).

### B. Cơ Chế Xác Thực Cookie (Authentication)
Tại file [AccountController.cs](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/Controllers/AccountController.cs):
- Sử dụng **Microsoft.AspNetCore.Authentication.Cookies**.
- Khi đăng nhập thành công, hệ thống mã hóa các thông tin cốt lõi (User ID, Tên hiển thị, Vai trò Role) vào Cookie được lưu ở trình duyệt của khách hàng.
- Việc phân quyền truy cập trang quản trị được quản lý nghiêm ngặt bằng thuộc tính `[Authorize(Roles = "Admin")]` ở file [AdminController.cs](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/Controllers/AdminController.cs).

### C. Quản Lý Dữ Liệu SQL Server (Entity Framework Core)
Tại file [ApplicationDbContext.cs](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/Models/ApplicationDbContext.cs):
- Bản đồ hóa toàn bộ 8 bảng dữ liệu SQL của bạn thành các lớp đối tượng C#.
- Sử dụng **Fluent API** để định hình chính xác mối quan hệ 1-N (DonHang - ChiTietDonHang), mối quan hệ 1-1 (TaiKhoan - NhanVien/KhachHang), và ràng buộc định dạng dữ liệu thập phân `decimal(18,0)`.

---

## 3. CÁC BƯỚC TRIỂN KHAI & CHẠY DỰ ÁN

### Bước 1: Tạo và nạp dữ liệu SQL Server
1. Mở công cụ **SQL Server Management Studio (SSMS)** hoặc **Azure Data Studio**.
2. Kết nối tới SQL Server Engine của bạn.
3. Tạo một Query mới và chạy toàn bộ mã Script SQL (bao gồm lệnh tạo Database `QuanAnNhatBan` và chèn 20 dòng dữ liệu mẫu) mà bạn đã cung cấp.

### Bước 2: Cấu hình kết nối Database
1. Mở file [appsettings.json](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/appsettings.json).
2. Thay đổi phần `Server=localhost;` trong chuỗi kết nối `DefaultConnection` thành Server Name của máy tính bạn (ví dụ: `Server=DESKTOP-XXXX\\SQLEXPRESS;`).

### Bước 3: Biên dịch và Khởi chạy dự án
Bạn có thể chạy dự án theo 2 cách:

**Cách 1: Sử dụng Visual Studio (Khuyên dùng)**
1. Mở ứng dụng **Visual Studio** (phiên bản 2022 trở lên).
2. Chọn **Open a project or solution** và tìm tới thư mục chứa file [QuanAnNhatBan.csproj](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/QuanAnNhatBan.csproj).
3. Đợi Visual Studio tự động khôi phục các gói thư viện NuGet (Restore NuGet Packages).
4. Nhấn phím **F5** hoặc nút **Play (Kiwami)** để khởi chạy trên trình duyệt.

**Cách 2: Sử dụng dòng lệnh Terminal**
1. Mở cửa sổ CMD / PowerShell tại thư mục `e:\Cac_Mon_Hoc\CongNghePhanMem\BTL\`.
2. Thực hiện lệnh khôi phục thư viện và biên dịch:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Chạy dự án:
   ```bash
   dotnet run
   ```
4. Mở trình duyệt và truy cập vào đường dẫn hiển thị trên màn hình console (thường là `http://localhost:5000` hoặc `https://localhost:5001`).

---

## 4. TÀI KHOẢN TRẢI NGHIỆM HỆ THỐNG MẪU (TEST ACCOUNTS)

Hệ thống đã được nạp sẵn 20 tài khoản nhân viên và khách hàng để bạn kiểm tra thử các luồng hoạt động:

1. **Quyền Quản Trị (Admin)**:
   - Tên đăng nhập: `admin_an`
   - Mật khẩu: `12345`
   - *Quyền hạn: Truy cập được toàn bộ hệ thống, xem biểu đồ doanh thu tự động, thêm/sửa/xóa món ăn thực đơn, cập nhật trạng thái đơn hàng từ khách.*

2. **Quyền Khách Hàng (Customer)**:
   - Quý khách có thể tự tạo tài khoản mới ngay trên giao diện bằng cách nhấp vào nút **Đăng ký** trên thanh Navbar (Họ tên, SĐT, Tên đăng nhập, Mật khẩu).
   - Sau khi đăng ký xong, đăng nhập bằng tài khoản mới tạo để thực hiện chức năng đặt bàn/chọn món.

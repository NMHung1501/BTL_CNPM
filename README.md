# 🍣 極 KIWAMI - Premium Japanese Restaurant Website
> **Dự án Website Nhà Hàng Nhật Bản Cao Cấp tích hợp Mô hình MVC và Trải nghiệm Đồ họa 3D tương tác.**

[![Framework](https://img.shields.io/badge/Framework-ASP.NET%20Core%208.0%20MVC-blueviolet?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-red?style=for-the-badge&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![Graphics](https://img.shields.io/badge/Graphics-Three.js%20%26%20GSAP-darkgreen?style=for-the-badge&logo=three.js)](https://threejs.org/)
[![Style](https://img.shields.io/badge/Style-Tailwind%20CSS-blue?style=for-the-badge&logo=tailwind-css)](https://tailwindcss.com/)

---

## 🌟 GIỚI THIỆU CHUNG
**KIWAMI** là một giải pháp website toàn diện dành cho nhà hàng ẩm thực Nhật Bản cao cấp. Dự án ứng dụng kiến trúc **MVC (Model-View-Controller)** phía Backend để xử lý các nghiệp vụ quản lý dữ liệu chặt chẽ và cơ chế xác thực phân quyền an toàn, kết hợp cùng **WebGL (Three.js)** và **GSAP** ở phía Frontend để đem lại trải nghiệm giao diện 3D tương tác động vô cùng sống động cho thực khách.

---

## 🚀 CÁC TÍNH NĂNG NỔI BẬT

### 1. 3D Landing Page (Trải nghiệm thực khách)
*   **Không gian 3D Cinematic**: Kết hợp sương mù sinh động (`THREE.FogExp2`) và hệ thống bụi vàng ấm (`Dust Particles`) bay lửng lơ trong không khí tạo cảm giác sang trọng.
*   **Mô hình Món ăn 3D**: Dựng hình học đĩa đá phiến đen, đũa, và đĩa cơm cuộn Sushi Cá Hồi tươi ngon (salmon topping với vân cá đặc trưng).
*   **Hiệu ứng Khói Steam**: Tạo lập một **Hệ thống hạt (Particle System)** mô phỏng khói ấm bay lên liên tục từ món ăn.
*   **Scroll Parallax với GSAP**: Liên kết cuộn trang với vị trí Camera 3D, tự động xoay và di chuyển đĩa ăn mượt mà khi người dùng cuộn qua các phân cảnh giới thiệu.

### 2. Luồng Gọi Món & Xác Thực (User Flow)
*   **Thực đơn tương tác**: Lọc nhanh món ăn theo danh mục (Sushi, Sashimi, Ramen...), quản lý giỏ hàng trực tiếp dưới Client bằng `localStorage` để có tốc độ phản hồi tức thì.
*   **Bảo mật đặt bàn**: Chức năng đặt bàn & thanh toán hóa đơn yêu cầu bắt buộc đăng ký/đăng nhập.
*   **Xác thực Cookie**: Hệ thống tự động mã hóa thông tin Claims và phân quyền bảo mật, tự động khôi phục ngữ cảnh giỏ hàng sau khi người dùng đăng nhập thành công.

### 3. Admin Dashboard (Trực quan hóa quản trị)
*   **SaaS Dashboard UI**: Bố cục Sidebar gọn gàng chuẩn hiện đại, responsive hoàn toàn.
*   **Biểu đồ Thống kê**: Tích hợp **Chart.js** vẽ biểu đồ doanh thu theo tháng trực tiếp từ SQL Server.
*   **CRUD Nghiệp Vụ**:
    *   *Quản lý Món ăn (Products)*: Thêm, Xem, Sửa, Xóa thông tin món ăn (Hình ảnh, Giá, Tên, Phân loại, Mô tả).
    *   *Quản lý Đơn hàng (Orders)*: Theo dõi danh sách đơn hàng, lọc theo trạng thái, cập nhật trạng thái đơn (Pending, Preparing, Completed, Canceled).

---

## 📂 SƠ ĐỒ CẤU TRÚC THƯ MỤC
```text
BTL/
├── Models/                     # [M] - Thực thể dữ liệu & Entity Framework Core
│   ├── NhanVien.cs             # Nhân viên nhà hàng
│   ├── KhachHang.cs            # Khách hàng đặt món
│   ├── MonAn.cs                # Món ăn trong thực đơn (Hình ảnh, giá, mô tả...)
│   ├── KhuyenMai.cs            # Chương trình khuyến mại, mã voucher giảm giá
│   ├── DonHang.cs              # Hóa đơn đặt món của khách
│   ├── ChiTietDonHang.cs       # Danh sách các món ăn trong đơn hàng
│   ├── TaiKhoan.cs             # Tài khoản đăng nhập hệ thống (Mở rộng cho Khách hàng)
│   ├── DanhGia.cs              # Phản hồi/Đánh giá sao của thực khách
│   └── ApplicationDbContext.cs # DbContext chứa Fluent API ánh xạ SQL Server
│
├── Controllers/                # [C] - Xử lý Logic điều hướng & Nghiệp vụ
│   ├── HomeController.cs       # Đọc signature dishes hiển thị Landing Page 3D
│   ├── AccountController.cs    # Đăng ký, Đăng nhập, Đăng xuất, Lưu Cookie
│   ├── OrderController.cs      # Thực đơn, Giỏ hàng, Lưu hóa đơn đặt món [Authorize]
│   └── AdminController.cs      # Quản trị Admin (Dashboard, CRUD Món/Đơn) [Authorize(Roles="Admin")]
│
├── Views/                      # [V] - Giao diện Razor Pages (.cshtml)
│   ├── Shared/
│   │   └── _Layout.cshtml      # Layout nền tảng (Nhúng CDN Tailwind CSS, Three.js, GSAP)
│   ├── Home/
│   │   └── Index.cshtml        # Landing Page 3D & GSAP Camera Animation
│   ├── Account/
│   │   ├── Login.cshtml        # Trang Đăng nhập Dark Luxury
│   │   └── Register.cshtml     # Trang Đăng ký Khách hàng
│   ├── Order/
│   │   ├── Index.cshtml        # Menu đặt món, JS Giỏ hàng LocalStorage
│   │   └── OrderSuccess.cshtml # Hóa đơn đặt hàng thành công
│   └── Admin/
│       ├── Dashboard.cshtml    # Dashboard, biểu đồ Chart.js thống kê
│       ├── MonAn.cshtml        # Danh sách món ăn CRUD
│       ├── MonAnCreate.cshtml  # Biểu mẫu thêm mới món ăn
│       ├── MonAnEdit.cshtml    # Biểu mẫu sửa món ăn
│       └── DonHang.cshtml      # Quản lý & Cập nhật trạng thái đơn hàng
│
├── appsettings.json            # Chuỗi kết nối Database Connection String
├── Program.cs                  # File khởi tạo dịch vụ hệ thống & Cấu hình Routes
└── QuanAnNhatBan.csproj        # Khai báo các thư viện NuGet (EF Core, SQL Server)
```

---

## 🛠️ HƯỚNG DẪN CÀI ĐẶT & CHẠY LOCAL

### Yêu cầu hệ thống:
*   Đã cài đặt [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) hoặc mới hơn.
*   Đã cài đặt **SQL Server** (LocalDB, Express hoặc Enterprise) và công cụ **SSMS**.

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
1. Mở phần mềm quản trị cơ sở dữ liệu **SSMS** hoặc **Azure Data Studio**.
2. Copy đoạn script SQL khởi tạo cơ sở dữ liệu `QuanAnNhatBan` mà bạn có (bao gồm cấu trúc bảng và 20 dòng dữ liệu mẫu) và chạy lệnh (Execute).

### Bước 2: Cấu hình Connection String
1. Mở file [appsettings.json](file:///e:/Cac_Mon_Hoc/CongNghePhanMem/BTL/appsettings.json) trong thư mục dự án.
2. Cập nhật thuộc tính `ConnectionStrings.DefaultConnection` sao cho trùng khớp với thông tin SQL Server cục bộ của bạn:
   ```json
   "DefaultConnection": "Server=TÊN_SERVER_CỦA_BẠN;Database=QuanAnNhatBan;Trusted_Connection=True;TrustServerCertificate=True"
   ```

### Bước 3: Build & Chạy Dự Án
1. Mở cửa sổ dòng lệnh (PowerShell hoặc CMD) tại thư mục dự án `e:\Cac_Mon_Hoc\CongNghePhanMem\BTL`.
2. Khôi phục các thư viện NuGet phụ thuộc:
   ```bash
   dotnet restore
   ```
3. Khởi chạy ứng dụng:
   ```bash
   dotnet run
   ```
4. Mở trình duyệt web của bạn và truy cập vào địa chỉ mặc định của cổng chạy (Ví dụ: `https://localhost:7001` hoặc `http://localhost:5000` - chi tiết sẽ hiển thị trong terminal).

---

## 🔑 TÀI KHOẢN TRẢI NGHIỆM HỆ THỐNG
*   **Tài khoản Quản Trị (Admin)**:
    *   Tên đăng nhập: `admin_an`
    *   Mật khẩu: `12345`
    *   *Chức năng kiểm thử: Xem biểu đồ thống kê doanh thu tự động, CRUD món ăn thực đơn, phê duyệt và thay đổi trạng thái đơn hàng của khách hàng.*
*   **Tài khoản Khách Hàng**:
    *   Quý khách có thể tự tạo nhanh tài khoản bằng chức năng **Đăng ký** trên thanh điều hướng, sau đó đăng nhập để trải nghiệm luồng chọn món và lưu hóa đơn thực tế vào cơ sở dữ liệu SQL Server.

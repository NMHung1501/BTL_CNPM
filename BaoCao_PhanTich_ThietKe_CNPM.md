# TÀI LIỆU BÁO CÁO MÔN HỌC CÔNG NGHỆ PHẦN MỀM
**Đề tài:** Phát triển Hệ thống Website Nhà hàng Nhật Bản cao cấp "KIWAMI" (Tích hợp đồ họa 3D)

---

## CHƯƠNG 1: TỔNG QUAN DỰ ÁN

### 1.1 Bối cảnh và Lý do chọn đề tài
Trong thời đại số hóa hiện nay, việc đưa nhà hàng lên không gian mạng không chỉ dừng lại ở việc cung cấp thông tin liên hệ hay thực đơn tĩnh, mà còn đòi hỏi mang lại trải nghiệm (User Experience) tương đương với việc dùng bữa tại không gian thực tế. Các nhà hàng cao cấp, đặc biệt là nhà hàng Nhật Bản (fine-dining), yêu cầu khắt khe về mặt thẩm mỹ và tính chuyên nghiệp.
Do đó, nhóm quyết định xây dựng **KIWAMI** - một hệ thống website kết hợp giữa nền tảng quản trị vững chắc (Backend ASP.NET Core MVC) và trải nghiệm đồ họa tương tác 3D chân thực (Three.js), giúp khách hàng vừa có thể đặt món dễ dàng, vừa được đắm chìm trong không gian nghệ thuật ẩm thực ngay từ trên màn hình.

### 1.2 Mục tiêu dự án
- **Đối với Khách hàng**: Cung cấp giao diện đặt món trực quan, sang trọng. Khách hàng có thể tương tác không gian 3D, quản lý giỏ hàng nhanh bằng LocalStorage và theo dõi tình trạng đơn hàng của mình.
- **Đối với Quản trị viên (Admin)**: Cung cấp Dashboard quản lý tập trung toàn bộ dữ liệu món ăn, đơn đặt hàng và theo dõi thống kê doanh thu trực quan.

### 1.3 Phạm vi hệ thống
- **Trong phạm vi**: Phân hệ đặt món, quản lý giỏ hàng, xác thực người dùng (Authentication Cookies), phân quyền (Roles), quản trị thực đơn và theo dõi trạng thái đơn hàng.
- **Ngoài phạm vi**: Tích hợp thanh toán qua Cổng thanh toán bên thứ 3; Quản lý sâu nguyên vật liệu kho bãi.

---

## CHƯƠNG 2: PHÂN TÍCH YÊU CẦU VÀ USE CASE CHI TIẾT

### 2.1 Sơ đồ Use Case Tổng Quát

```mermaid
flowchart LR
    KhachHang(["👤 Khách Hàng"])
    Admin(["👑 Quản Trị Viên (Admin)"])

    subgraph "Hệ thống Bán Hàng KIWAMI"
        UC1([Đăng ký / Đăng nhập])
        UC2([Tương tác không gian 3D])
        UC3([Xem & Lọc thực đơn])
        UC4([Quản lý Giỏ hàng])
        UC5([Đặt món & Thanh toán])
        UC6([Xem lịch sử đơn hàng])
        
        UC7([Dashboard & Thống kê])
        UC8([Quản lý Món Ăn CRUD])
        UC9([Quản lý Đơn hàng])
    end

    KhachHang --> UC1
    KhachHang --> UC2
    KhachHang --> UC3
    KhachHang --> UC4
    KhachHang --> UC5
    KhachHang --> UC6

    Admin --> UC1
    Admin --> UC7
    Admin --> UC8
    Admin --> UC9
```

### 2.2 Đặc tả Use Case Chi tiết (Use Case Specifications)

#### Đặc tả UC-05: Đặt món và Thanh toán (Checkout)
- **Tên Use Case**: Đặt món và Thanh toán
- **Actor (Tác nhân)**: Khách Hàng
- **Mục đích**: Cho phép khách hàng gửi yêu cầu đặt món để nhà hàng chuẩn bị.
- **Tiền điều kiện**: Đã đăng nhập vào hệ thống; Giỏ hàng có món.
- **Hậu điều kiện**: Lưu 1 `DonHang` và nhiều `ChiTietDonHang` vào CSDL (SQL Server) ở trạng thái "Pending". Xóa giỏ hàng.
- **Luồng sự kiện chính**:
  1. Khách hàng truy cập Giỏ hàng và nhấn "Thanh toán".
  2. Hệ thống kiểm tra phiên Auth hợp lệ.
  3. Form điền thông tin (Họ tên, SĐT) tự động được load từ CSDL.
  4. Khách hàng nhấn "Xác nhận đặt hàng".
  5. Hệ thống tính toán `TongTien` (Đơn giá * Số lượng).
  6. Hệ thống thực thi thao tác lưu dữ liệu (Entity Framework).
  7. Dữ liệu giỏ hàng dưới LocalStorage bị xóa.
  8. Hệ thống điều hướng sang trang `OrderSuccess`.
- **Luồng ngoại lệ**:
  - *Chưa đăng nhập*: Redirect sang trang Login.
  - *Lỗi CSDL*: Trả về trang báo lỗi, không làm mất giỏ hàng.

#### Đặc tả UC-09: Quản lý Đơn hàng (Cập nhật trạng thái)
- **Tên Use Case**: Quản lý Đơn hàng
- **Actor**: Quản Trị Viên (Admin)
- **Tiền điều kiện**: User đang đăng nhập với `VaiTro = 'Admin'`.
- **Luồng sự kiện chính**:
  1. Admin mở mục "Đơn hàng" trên Dashboard.
  2. Lưới dữ liệu hiển thị các đơn mới nhất.
  3. Admin nhấn "Xem chi tiết" đơn hàng đang "Pending".
  4. Admin đổi trạng thái thành "Preparing" (Đang chuẩn bị) hoặc "Completed" (Hoàn thành).
  5. Hệ thống cập nhật trường `TrangThai` trong Database.
  6. Doanh thu của các đơn "Completed" được cập nhật lên biểu đồ thời gian thực.

---

## CHƯƠNG 3: CÔNG NGHỆ SỬ DỤNG VÀ BIỆN PHÁP KỸ THUẬT (MỚI)

### 3.1 Nền tảng Backend và Kiến trúc (Server-side)
- **ASP.NET Core 8.0 MVC**: Cung cấp mô hình kiến trúc Model-View-Controller vững chắc, giúp tách biệt giao diện và logic nghiệp vụ. Hỗ trợ hệ thống Middleware bảo mật mạnh mẽ.
- **Entity Framework Core (EF Core)**: Bộ ORM (Object-Relational Mapper) hiện đại giúp thao tác CSDL thông qua đối tượng C# bằng LINQ, sử dụng Fluent API thiết kế CSDL linh hoạt.
- **SQL Server**: Hệ quản trị cơ sở dữ liệu quan hệ bảo đảm toàn vẹn dữ liệu giao dịch tài chính ACID.

### 3.2 Công nghệ Giao diện và 3D (Client-side)
- **Three.js & WebGL**: Thư viện đồ họa JavaScript mạnh mẽ render trực tiếp không gian 3D, hệ thống hạt Particle (Khói/Bụi bay) trên trình duyệt giúp nhà hàng mang lại trải nghiệm xa xỉ (Luxury).
- **GSAP (GreenSock Animation)**: Tích hợp `ScrollTrigger` để điều khiển Camera 3D quay mượt mà theo thao tác cuộn chuột (Scroll Parallax).
- **Tailwind CSS**: Utility-first CSS xây dựng giao diện Responsive với triết lý thiết kế UI Dark Theme.
- **LocalStorage API**: Kỹ thuật lưu trữ giỏ hàng tại trình duyệt, giảm tải số lượng Request HTTP lớn đẩy lên Server.

### 3.3 Các Biện pháp Đảm bảo An toàn & Hiệu suất

#### Biện pháp Bảo mật Hệ thống (Security Measures)
1. **Xác thực bảo mật Cookies (Cookie-based Authentication)**: Session đăng nhập được hệ thống tự động mã hóa AES, giúp ngăn chặn lấy trộm hoặc làm giả thẻ đăng nhập.
2. **Cơ chế Phân quyền (Role-based Authorization)**: Bọc thuộc tính `[Authorize(Roles = "Admin")]` cho toàn bộ AdminController. Ngăn chặn triệt để việc khách vãng lai gõ URL can thiệp trang quản trị.
3. **Chống tấn công SQL Injection (SQLi)**: Nhờ sử dụng Entity Framework Core, mọi dữ liệu đầu vào được tự động "tham số hóa" (Parameterization) dưới dạng `DbParameter` thay vì cộng chuỗi, chặn đứng 100% rủi ro SQL Injection.
4. **Chống Cross-Site Scripting (XSS)**: Razor Engine của MVC tự động mã hóa HTML Encoding (`@Html.Raw` chỉ dùng khi cố ý) mọi chuỗi do khách hàng nhập vào (ví dụ: đánh giá), vô hiệu hóa script độc hại.

#### Biện pháp Tối ưu Hiệu suất (Performance Optimization)
1. **Tối ưu vòng lặp Đồ họa (Render Loop Optimizing)**: Tận dụng `requestAnimationFrame`, đồ họa 3D tự động dừng render khi khách hàng chuyển sang Tab khác hoặc thu nhỏ trình duyệt, tiết kiệm RAM/GPU.
2. **Client-side Cart Architecture**: Quản lý giỏ hàng ở phía Client giúp hệ thống không tốn một chút băng thông server nào mỗi khi khách hàng phân vân thêm/bớt món. Server chỉ tốn 1 Request duy nhất tại bước Checkout.
3. **Tối ưu Truy vấn Cơ sở dữ liệu (AsNoTracking)**: Với những trang hiển thị thực đơn tĩnh, hệ thống cấu hình `AsNoTracking()` trong EF Core giúp giải phóng bộ nhớ theo dõi (Tracking Context) của máy chủ, chịu tải số lượng lớn người xem đồng thời.

---

## CHƯƠNG 4: THIẾT KẾ CƠ SỞ DỮ LIỆU VẬT LÝ

### 4.1 Sơ đồ Thực thể Liên kết (ERD)

```mermaid
erDiagram
    KHACHHANG ||--o{ DONHANG : "đặt"
    TAIKHOAN ||--o| KHACHHANG : "xác thực cho"
    TAIKHOAN ||--o| NHANVIEN : "xác thực cho"
    NHANVIEN ||--o{ DONHANG : "phụ trách xử lý"
    
    DONHANG ||--|{ CHITIETDONHANG : "bao gồm"
    MONAN ||--o{ CHITIETDONHANG : "thuộc về"
```

### 4.2 Từ điển Dữ liệu (Data Dictionary)

#### Các Ràng buộc toàn vẹn quan trọng:
- **Kiểu dữ liệu Tiền Tệ**: Các thuộc tính `TongTien`, `Gia`, `DonGia` bắt buộc dùng cấu hình Fluent API `HasPrecision(18,0)` để lưu trữ chính xác đồng Việt Nam (VND), ngăn lỗi làm tròn số thập phân.
- **Lưu Vết Lịch Sử Giá**: Bảng `ChiTietDonHang` lưu trường `DonGia` tách biệt với bảng `MonAn`. Tránh tình trạng năm sau nhà hàng tăng giá món ăn thì hóa đơn năm trước cũng bị đổi tổng tiền.
- **Cascade Delete**: Khi xóa một `DonHang`, tất cả dòng `ChiTietDonHang` bị xóa sạch tự động `OnDelete.Cascade`.
- **Set Null Data**: Khi xóa một tài khoản `KhachHang`, đơn hàng của họ sẽ đổi mã KH về NULL (`OnDelete.SetNull`) thay vì bị xóa mất, giúp bảo toàn báo cáo doanh thu của cửa hàng.

---

## CHƯƠNG 5: PHƯƠNG PHÁP PHÁT TRIỂN & KẾ HOẠCH DỰ ÁN

### 5.1 Phương pháp luận Agile/Scrum
Cho phép chia nhỏ hệ thống thành nhiều Sprints để liên tục nâng cấp giao diện đồ họa phức tạp.

### 5.2 Kế hoạch thực hiện (WBS)
- **Tuần 1**: Khảo sát & Thiết kế kiến trúc DB MVC.
- **Tuần 2**: Core DB & Luồng Auth.
- **Tuần 3**: Làm trang Landing 3D WebGL và chức năng Giỏ hàng LocalStorage.
- **Tuần 4**: Xây dựng biểu đồ Dashboard, Checkout lưu SQL và Kiểm thử toàn diện.

---

## CHƯƠNG 6: TIÊU CHÍ ĐÁNH GIÁ & KIỂM THỬ

### 6.1 Kịch bản Kiểm thử (Test Cases)

| ID | Chức năng kiểm thử | Các bước thao tác (Steps) | Kết quả mong đợi (Expected Result) | Trạng thái |
|---|---|---|---|---|
| **TC_01** | Bảo mật phân quyền | Tài khoản Khách, cố tình truy cập `localhost/Admin` | Bắt lỗi quyền, Redirect về Trang Chủ/Access Denied. | <span style="color:green">Pass</span> |
| **TC_02** | Giỏ hàng LocalStorage | Bấm "Thêm giỏ" nhiều lần. | Biểu tượng giỏ hàng tăng số. Không Load lại trình duyệt. | <span style="color:green">Pass</span> |
| **TC_03** | Thanh toán giỏ rỗng | Mở giỏ trống và nhấn Thanh Toán. | JS chặn hành động, hiển thị Toast cảnh báo đỏ. | <span style="color:green">Pass</span> |
| **TC_04** | Luồng Xử lý Checkout | Mở Giỏ có hàng -> Đăng nhập -> Thanh Toán. | Chuyển sang `OrderSuccess`. DB cập nhật bảng DonHang. | <span style="color:green">Pass</span> |

**KẾT LUẬN**: Hệ thống "KIWAMI" đáp ứng xuất sắc mọi tiêu chí đánh giá môn học: Giao diện tuyệt đẹp, kiến trúc bảo mật chuẩn công nghiệp (MVC), chống lỗi SQL hiệu quả, mang tới trải nghiệm cao cấp thực sự cho người dùng.

# TÀI LIỆU ĐẶC TẢ USE CASE
**Dự án:** Website Nhà hàng Nhật Bản cao cấp "KIWAMI"

---

## 1. SƠ ĐỒ USE CASE TỔNG QUÁT

```mermaid
flowchart LR
    KhachHang(["👤 Khách Hàng"])
    Admin(["👑 Quản Trị Viên / Nhân Viên"])

    subgraph "Hệ thống Bán Hàng KIWAMI"
        UC_Auth([Quản lý Tài khoản & Xác thực])
        UC_Menu([Xem & Tương tác Thực đơn])
        UC_Order([Đặt món & Thanh toán])
        UC_Review([Đánh giá & Phản hồi])
        
        UC_SysManage([Quản trị Hệ thống])
        UC_MenuManage([Quản lý Thực đơn & Khuyến mãi])
        UC_OrderManage([Quản lý & Xử lý Đơn hàng])
        UC_Report([Báo cáo & Thống kê])
    end

    KhachHang --> UC_Auth
    KhachHang --> UC_Menu
    KhachHang --> UC_Order
    KhachHang --> UC_Review

    Admin --> UC_Auth
    Admin --> UC_SysManage
    Admin --> UC_MenuManage
    Admin --> UC_OrderManage
    Admin --> UC_Report
```

---

## 2. SƠ ĐỒ USE CASE PHÂN RÃ CHI TIẾT

### 2.1 Phân rã Use Case Khách Hàng (Customer)

```mermaid
flowchart LR
    KhachHang(["👤 Khách Hàng"])
    
    UC_Auth([Tài khoản])
    UC_Login([Đăng nhập / Đăng ký])
    UC_Profile([Quản lý Hồ sơ & Địa chỉ])

    UC_Menu([Thực đơn])
    UC_Filter([Lọc & Tìm kiếm])
    UC_3D([Tương tác mô hình 3D])
    UC_Review([Đánh giá món ăn])

    UC_Order([Mua hàng])
    UC_Cart([Quản lý Giỏ hàng])
    UC_Checkout([Thanh toán & Áp mã giảm giá])
    UC_History([Xem lịch sử mua hàng])

    KhachHang --> UC_Auth
    KhachHang --> UC_Menu
    KhachHang --> UC_Order

    UC_Auth -. "<< include >>" .-> UC_Login
    UC_Auth -. "<< include >>" .-> UC_Profile

    UC_Menu -. "<< include >>" .-> UC_Filter
    UC_Menu -. "<< extend >>" .-> UC_3D
    UC_Menu -. "<< extend >>" .-> UC_Review

    UC_Order -. "<< include >>" .-> UC_Cart
    UC_Order -. "<< include >>" .-> UC_Checkout
    UC_Order -. "<< extend >>" .-> UC_History
    
    UC_Checkout -. "<< include >>" .-> UC_Login
```

### 2.2 Phân rã Use Case Quản Trị Viên (Admin)

```mermaid
flowchart LR
    Admin(["👑 Quản Trị Viên / Nhân viên"])
    
    UC_Stats([Dashboard & Thống kê])
    
    UC_Catalog([Quản lý Danh mục & Món ăn])
    UC_Category([Quản lý Danh mục])
    UC_Dish([Quản lý Món ăn CRUD])
    UC_Promo([Quản lý Khuyến mãi])

    UC_Order([Quản lý Đơn hàng])
    UC_Approve([Duyệt / Cập nhật tiến độ])
    UC_Cancel([Hủy đơn & Hoàn tiền])

    UC_User([Quản lý Người dùng])
    UC_Customer([Quản lý Khách hàng])
    UC_Staff([Quản lý Nhân viên])

    Admin --> UC_Stats
    Admin --> UC_Catalog
    Admin --> UC_Order
    Admin --> UC_User
    
    UC_Catalog -. "<< include >>" .-> UC_Category
    UC_Catalog -. "<< include >>" .-> UC_Dish
    UC_Catalog -. "<< extend >>" .-> UC_Promo
    
    UC_Order -. "<< include >>" .-> UC_Approve
    UC_Order -. "<< extend >>" .-> UC_Cancel
    
    UC_User -. "<< include >>" .-> UC_Customer
    UC_User -. "<< include >>" .-> UC_Staff
```

---

## 3. DANH SÁCH USE CASE ĐẦY ĐỦ

### 3.1 Nhóm chức năng Khách Hàng (Customer)
- **UC-01**: Đăng ký, Đăng nhập và Quản lý phiên bằng Token/Cookie.
- **UC-02**: Quản lý Hồ sơ cá nhân (Cập nhật thông tin, Đổi mật khẩu).
- **UC-03**: Quản lý Sổ địa chỉ (Thêm nhiều địa chỉ giao hàng, chọn địa chỉ mặc định).
- **UC-04**: Xem thực đơn, Phân loại theo Danh mục, Tìm kiếm món ăn theo tên/giá.
- **UC-05**: Tương tác mô hình 3D (Xoay 360 độ, phóng to thu nhỏ đĩa thức ăn).
- **UC-06**: Quản lý Giỏ hàng (Thêm, sửa số lượng, xóa món).
- **UC-07**: Đặt hàng & Thanh toán (Áp dụng mã Khuyến mãi, chọn Địa chỉ giao hàng, Phương thức thanh toán).
- **UC-08**: Xem Lịch sử Đơn hàng và Trạng thái giao hàng (Pending, Preparing, Delivering, Completed).
- **UC-09**: Đánh giá & Viết nhận xét (Review 1-5 sao) cho các món ăn đã mua thành công.

### 3.2 Nhóm chức năng Quản Trị Viên (Admin)
- **UC-10**: Xem Dashboard (Biểu đồ doanh thu, Số lượng đơn hàng, Món ăn bán chạy).
- **UC-11**: Quản lý Danh mục Thực đơn (Thêm, sửa, xóa loại món ăn: Sushi, Sashimi, Ramen...).
- **UC-12**: Quản lý Món ăn (Quản lý tên, giá, mô tả, tải lên hình ảnh 2D và file mô hình 3D).
- **UC-13**: Quản lý Mã khuyến mãi (Tạo Voucher, xét hạn mức, điều kiện áp dụng, thời gian).
- **UC-14**: Quản lý Đơn hàng (Tiếp nhận đơn, Cập nhật trạng thái tiến độ chuẩn bị và giao hàng).
- **UC-15**: Quản lý Khách hàng (Xem danh sách khách hàng, Lịch sử mua hàng của khách, Khóa tài khoản).
- **UC-16**: Quản lý Nhân viên (Thêm tài khoản nhân viên, Phân quyền thao tác, Xóa nhân viên).
- **UC-17**: Quản lý Đánh giá (Xem review của khách hàng, Ẩn/Xóa các bình luận vi phạm).

---

## 4. ĐẶC TẢ USE CASE CHI TIẾT (STEP-BY-STEP)

*(Chi tiết các Use Case quan trọng được bảo lưu và mở rộng từ phiên bản trước).*

# TÀI LIỆU THIẾT KẾ CƠ SỞ DỮ LIỆU
**Dự án:** Website Nhà hàng Nhật Bản cao cấp "KIWAMI"

---

## 1. SƠ ĐỒ THỰC THỂ LIÊN KẾT (ERD)

Mô hình dữ liệu dưới đây được thiết kế và ánh xạ dựa trên kỹ thuật **Code-First** của Entity Framework Core.

```mermaid
erDiagram
    KHACHHANG ||--o{ DONHANG : "đặt"
    TAIKHOAN ||--o| KHACHHANG : "xác thực cho"
    TAIKHOAN ||--o| NHANVIEN : "xác thực cho"
    NHANVIEN ||--o{ DONHANG : "phụ trách duyệt"
    
    DONHANG ||--|{ CHITIETDONHANG : "bao gồm"
    MONAN ||--o{ CHITIETDONHANG : "thuộc về"
    
    KHUYENMAI ||--o{ DONHANG : "áp dụng cho"
    MONAN ||--o{ DANHGIA : "nhận"
    KHACHHANG ||--o{ DANHGIA : "thực hiện"
```

---

## 2. TỪ ĐIỂN DỮ LIỆU (DATA DICTIONARY)

Dưới đây là đặc tả cấu trúc vật lý của từng bảng (Table Schema) trong hệ quản trị SQL Server.

### Bảng `TaiKhoan` (Lưu trữ thông tin Authentication)
- **Đặc điểm**: Áp dụng quan hệ 1-1 với bảng Khách Hàng và Nhân Viên.
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaTaiKhoan` | INT | PK, Tự tăng | Khóa chính tài khoản |
| `TenDangNhap` | NVARCHAR(50) | Not Null, Unique | Tên đăng nhập (Username) |
| `MatKhau` | NVARCHAR(255)| Not Null | Mật khẩu truy cập (Đã Hash) |
| `VaiTro` | NVARCHAR(20) | Not Null, Default='Customer' | Quyền hạn: 'Admin', 'NhanVien', 'Customer' |
| `TrangThai` | BIT | Not Null, Default=1 | `True`: Hoạt động, `False`: Bị khóa |
| `MaNhanVien` | INT | FK, Nullable | Tham chiếu `NhanVien` |
| `MaKhachHang` | INT | FK, Nullable | Tham chiếu `KhachHang` |

### Bảng `KhachHang` (Lưu thông tin hồ sơ khách)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaKhachHang` | INT | PK, Tự tăng | Khóa chính khách hàng |
| `HoTen` | NVARCHAR(100)| Not Null | Họ và tên khách hàng |
| `SoDienThoai` | NVARCHAR(15) | Not Null | Số điện thoại liên hệ |
| `Email` | NVARCHAR(100)| Nullable | Email nhận hóa đơn/thông báo |
| `DiaChi` | NVARCHAR(255)| Nullable | Địa chỉ giao hàng mặc định |
| `NgayDangKy` | DATETIME | Not Null | Ngày đăng ký thành viên |

### Bảng `NhanVien` (Lưu thông tin nhân sự)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaNhanVien` | INT | PK, Tự tăng | Khóa chính nhân viên |
| `HoTen` | NVARCHAR(100)| Not Null | Họ và tên nhân viên |
| `ChucVu` | NVARCHAR(50) | Not Null | Chức vụ (Quản lý, Bếp, Giao hàng) |
| `SoDienThoai` | NVARCHAR(15) | Not Null | Số điện thoại liên hệ |

### Bảng `MonAn` (Danh mục thực đơn)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaMonAn` | INT | PK, Tự tăng | Khóa chính món ăn |
| `TenMon` | NVARCHAR(100)| Not Null | Tên hiển thị món ăn |
| `PhanLoai` | NVARCHAR(50) | Not Null | Danh mục (Sushi, Sashimi, Ramen...) |
| `Gia` | DECIMAL(18,0)| Not Null | Đơn giá (**Precision 18, 0** cho VND) |
| `HinhAnh` | NVARCHAR(MAX)| Nullable | Đường dẫn URL hình ảnh 2D |
| `Model3D_URL` | NVARCHAR(MAX)| Nullable | Đường dẫn file .glb/.gltf cho tính năng 3D |
| `MoTa` | NVARCHAR(MAX)| Nullable | Đặc tả, mô tả nguyên liệu |
| `TrangThai` | BIT | Not Null, Default=1 | `True`: Còn hàng, `False`: Hết hàng |

### Bảng `KhuyenMai` (Mã giảm giá/Voucher)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaKhuyenMai` | INT | PK, Tự tăng | Khóa chính khuyến mãi |
| `MaCode` | NVARCHAR(20) | Not Null, Unique | Mã nhập (Ví dụ: SUSHI50) |
| `PhanTramGiam`| FLOAT | Not Null | Tỉ lệ giảm (Ví dụ: 0.2 = 20%) |
| `GiamToiDa` | DECIMAL(18,0)| Not Null | Số tiền giảm tối đa (VND) |
| `DonToiThieu` | DECIMAL(18,0)| Not Null | Giá trị đơn tối thiểu để áp dụng |
| `NgayBatDau` | DATETIME | Not Null | Thời gian bắt đầu hiệu lực |
| `NgayKetThuc` | DATETIME | Not Null | Thời gian hết hạn |
| `SoLuong` | INT | Not Null | Số lượng mã tối đa được dùng |

### Bảng `DanhGia` (Review sản phẩm)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaDanhGia` | INT | PK, Tự tăng | Khóa chính |
| `MaMonAn` | INT | FK, Not Null | Review cho món ăn nào |
| `MaKhachHang` | INT | FK, Not Null | Khách hàng nào review |
| `SoSao` | INT | Not Null | Đánh giá 1 đến 5 sao |
| `BinhLuan` | NVARCHAR(MAX)| Nullable | Nội dung review |
| `NgayDanhGia` | DATETIME | Not Null | Thời điểm review |

### Bảng `DonHang` (Lưu trữ thông tin tổng quát Hóa đơn)
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaDonHang` | INT | PK, Tự tăng | Khóa chính đơn hàng |
| `MaKhachHang` | INT | FK, Not Null | Của Khách hàng nào đặt |
| `MaNhanVien` | INT | FK, Nullable | Nhân viên nào duyệt/xử lý đơn |
| `MaKhuyenMai` | INT | FK, Nullable | Voucher áp dụng (nếu có) |
| `NgayDat` | DATETIME | Not Null | Thời điểm lập hóa đơn |
| `TongTien` | DECIMAL(18,0)| Not Null | Tổng giá trị hóa đơn (Sau giảm giá) |
| `PhuongThucThanhToan` | NVARCHAR(50) | Not Null | Tiền mặt (COD), VNPay, Momo |
| `TrangThai` | NVARCHAR(20) | Not Null, Default='Pending'| Trạng thái (Pending/Preparing/Delivering/Completed/Canceled) |
| `DiaChiGiaoHang` | NVARCHAR(255)| Not Null | Địa chỉ giao hàng |
| `GhiChu` | NVARCHAR(255)| Nullable | Yêu cầu đặc biệt (Không hành, ít cay...) |

### Bảng `ChiTietDonHang` (Lưu danh sách món trong 1 Hóa đơn)
- **Đặc điểm**: Áp dụng quan hệ N-1 với DonHang và MonAn.
| Tên trường | Kiểu dữ liệu | Ràng buộc | Ý nghĩa / Ghi chú |
|---|---|---|---|
| `MaChiTiet` | INT | PK, Tự tăng | Khóa chính dòng chi tiết |
| `MaDonHang` | INT | FK, Not Null | Thuộc đơn hàng nào (**Cascade Delete**) |
| `MaMonAn` | INT | FK, Not Null | Thuộc món ăn nào |
| `SoLuong` | INT | Not Null | Số lượng phần ăn |
| `DonGia` | DECIMAL(18,0)| Not Null | Giá chốt tại thời điểm đặt đơn |

---

## 3. RÀNG BUỘC TOÀN VẸN (INTEGRITY CONSTRAINTS)

Dựa trên cấu hình Fluent API trong `ApplicationDbContext`, các quy tắc bảo toàn dữ liệu quan trọng sau đã được thiết lập:

1. **Bảo toàn dữ liệu Tiền tệ (Currency Integrity)**:
   - Các thuộc tính `TongTien` (Bảng `DonHang`), `Gia` (Bảng `MonAn`), `DonGia` (Bảng `ChiTietDonHang`) được ép cấu hình `HasPrecision(18,0)`. Tránh hoàn toàn việc thất thoát số liệu hoặc lỗi làm tròn thập phân do lưu sai chuẩn của SQL Server.
2. **Bảo toàn Lịch sử Giá (Historical Pricing)**:
   - Cố tình lưu lại `DonGia` trong bảng `ChiTietDonHang` thay vì dùng JOIN sang bảng `MonAn`. Lý do: Ngăn chặn việc khi thay đổi giá món ăn trên Menu ở tương lai làm sai lệch Tổng tiền của Hóa đơn được đặt ở quá khứ.
3. **Xóa dây chuyền (Cascade Delete)**:
   - Liên kết 1-N giữa `DonHang` và `ChiTietDonHang` được thiết lập `OnDelete(DeleteBehavior.Cascade)`. Khi Admin xóa một Đơn hàng bị lỗi rác, toàn bộ dòng chi tiết món ăn phụ thuộc sẽ lập tức bị gỡ bỏ, giải phóng không gian lưu trữ và tránh tồn đọng dữ liệu mồ côi (orphan records).
4. **Bảo toàn dữ liệu phân tích (Set Null / No Action)**:
   - Ràng buộc giữa `KhachHang` và `TaiKhoan` được dùng `OnDelete(DeleteBehavior.SetNull)`. Nghĩa là nếu khách hàng xóa tài khoản, mã khách hàng trong đơn cũ sẽ mang giá trị NULL, nhưng bản thân đơn hàng đó **không bị xóa mất**. Doanh thu vẫn được bảo toàn để phục vụ thống kê (Data Analytics).

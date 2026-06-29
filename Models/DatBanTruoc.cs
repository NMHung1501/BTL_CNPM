using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("DatBanTruoc")]
    public class DatBanTruoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDatBan { get; set; }

        // Khách không cần đăng nhập, tự nhập thông tin
        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required]
        public DateTime NgayDen { get; set; }

        [Required]
        [StringLength(10)]
        public string GioUuTien { get; set; } = "12:00"; // "12:00", "18:30", ...

        [Required]
        [Range(1, 50)]
        public int SoNguoi { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        // Trạng thái: Pending | Confirmed | Canceled
        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; } = "Pending";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Liên kết tùy chọn với KhachHang nếu khách đã có tài khoản
        public int? MaKhachHang { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaDonHang { get; set; }

        [Required]
        public int MaKhachHang { get; set; }

        [Required]
        public int MaNhanVien { get; set; }

        public int? MaKhuyenMai { get; set; }

        [Required]
        public DateTime NgayDat { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal TongTien { get; set; }

        // Bổ sung để quản lý trạng thái đơn hàng theo yêu cầu (Pending, Preparing, Completed, Canceled)
        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; } = "Pending";

        // Số bàn (nullable: nếu là MangVe hoặc GiaoHang thì null)
        public int? SoBan { get; set; }

        // Loại đơn: TaiCho | MangVe | GiaoHang
        [StringLength(20)]
        public string LoaiDon { get; set; } = "TaiCho";

        // Ghi chú chung của toàn đơn hàng
        [StringLength(500)]
        public string? GhiChuDon { get; set; }

        // Navigation properties
        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien? NhanVien { get; set; }

        [ForeignKey("MaKhuyenMai")]
        public virtual KhuyenMai? KhuyenMai { get; set; }

        public virtual ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("ThanhToan")]
    public class ThanhToan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaThanhToan { get; set; }

        [Required]
        public int MaDonHang { get; set; }

        // Phương thức: TienMat | ChuyenKhoan | The
        [Required]
        [StringLength(20)]
        public string PhuongThuc { get; set; } = "TienMat";

        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal SoTien { get; set; }

        public DateTime NgayThanhToan { get; set; } = DateTime.Now;

        [StringLength(300)]
        public string? GhiChu { get; set; }

        // Trạng thái: ChuaThanhToan | DaThanhToan
        [Required]
        [StringLength(20)]
        public string TrangThaiTT { get; set; } = "ChuaThanhToan";

        // Navigation property
        [ForeignKey("MaDonHang")]
        public virtual DonHang? DonHang { get; set; }
    }
}

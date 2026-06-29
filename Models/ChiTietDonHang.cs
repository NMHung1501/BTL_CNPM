using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("ChiTietDonHang")]
    public class ChiTietDonHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaChiTiet { get; set; }

        [Required]
        public int MaDonHang { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal DonGia { get; set; }

        // Ghi chú riêng cho từng món: "không hành", "ít cay", "dị ứng tôm"...
        [StringLength(300)]
        public string? GhiChu { get; set; }

        // Trạng thái món trong bếp: Pending | Preparing | Ready | Served
        [StringLength(20)]
        public string TrangThaiMon { get; set; } = "Pending";

        // Navigation properties
        [ForeignKey("MaDonHang")]
        public virtual DonHang? DonHang { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn? MonAn { get; set; }
    }
}

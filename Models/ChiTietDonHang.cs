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

        // Navigation properties
        [ForeignKey("MaDonHang")]
        public virtual DonHang? DonHang { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn? MonAn { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("MonAn")]
    public class MonAn
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaMonAn { get; set; }

        [Required]
        [StringLength(100)]
        public string TenMon { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string PhanLoai { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Gia { get; set; }

        // Mở rộng phục vụ CRUD Admin & hiển thị Landing Page
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

        // Navigation properties
        public virtual ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }
        public virtual ICollection<DanhGia>? DanhGias { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("KhuyenMai")]
    public class KhuyenMai
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaKhuyenMai { get; set; }

        [Required]
        [StringLength(100)]
        public string TenChuongTrinh { get; set; } = string.Empty;

        [StringLength(20)]
        public string? MaGiamGia { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal PhanTramGiam { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal SoTienGiam { get; set; }

        [Required]
        public DateTime NgayBatDau { get; set; }

        [Required]
        public DateTime NgayKetThuc { get; set; }

        public bool TrangThai { get; set; } = true;

        // Navigation properties
        public virtual ICollection<DonHang>? DonHangs { get; set; }
    }
}

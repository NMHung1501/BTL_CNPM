using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("DanhGia")]
    public class DanhGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaDanhGia { get; set; }

        [Required]
        public int MaKhachHang { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [Required]
        [Range(1, 5)]
        public int DiemSo { get; set; }

        [StringLength(500)]
        public string? BinhLuan { get; set; }

        public DateTime NgayDanhGia { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn? MonAn { get; set; }
    }
}

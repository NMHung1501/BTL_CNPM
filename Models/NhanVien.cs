using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanAnNhatBan.Models
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaNhanVien { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ViTri { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<DonHang>? DonHangs { get; set; }
        public virtual TaiKhoan? TaiKhoan { get; set; }
    }
}

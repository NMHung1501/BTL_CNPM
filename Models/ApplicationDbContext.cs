using Microsoft.EntityFrameworkCore;

namespace QuanAnNhatBan.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NhanVien> NhanViens { get; set; } = null!;
        public DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public DbSet<MonAn> MonAns { get; set; } = null!;
        public DbSet<KhuyenMai> KhuyenMais { get; set; } = null!;
        public DbSet<DonHang> DonHangs { get; set; } = null!;
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = null!;
        public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public DbSet<DanhGia> DanhGias { get; set; } = null!;
        public DbSet<DatBanTruoc> DatBanTruocs { get; set; } = null!;
        public DbSet<ThanhToan> ThanhToans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình bảng NhanVien
            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.HasKey(e => e.MaNhanVien);
            });

            // Cấu hình bảng KhachHang
            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.HasKey(e => e.MaKhachHang);
            });

            // Cấu hình bảng MonAn
            modelBuilder.Entity<MonAn>(entity =>
            {
                entity.HasKey(e => e.MaMonAn);
                entity.Property(e => e.Gia).HasPrecision(18, 0);
            });

            // Cấu hình bảng KhuyenMai
            modelBuilder.Entity<KhuyenMai>(entity =>
            {
                entity.HasKey(e => e.MaKhuyenMai);
                entity.HasIndex(e => e.MaGiamGia).IsUnique();
                entity.Property(e => e.PhanTramGiam).HasPrecision(5, 2);
                entity.Property(e => e.SoTienGiam).HasPrecision(18, 0);
            });

            // Cấu hình bảng DonHang
            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.HasKey(e => e.MaDonHang);
                entity.Property(e => e.TongTien).HasPrecision(18, 0);
                entity.Property(e => e.TrangThai).HasDefaultValue("Pending");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.NhanVien)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.MaNhanVien)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.KhuyenMai)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.MaKhuyenMai)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Cấu hình bảng ChiTietDonHang
            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.HasKey(e => e.MaChiTiet);
                entity.Property(e => e.DonGia).HasPrecision(18, 0);

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.MaDonHang)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.MonAn)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.MaMonAn)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // Cấu hình bảng TaiKhoan
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.HasKey(e => e.MaTaiKhoan);
                entity.HasIndex(e => e.TenDangNhap).IsUnique();

                // Liên kết với Nhân viên (1-1)
                entity.HasOne(d => d.NhanVien)
                    .WithOne(p => p.TaiKhoan)
                    .HasForeignKey<TaiKhoan>(d => d.MaNhanVien)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                // Liên kết với Khách hàng (1-1) - Bổ sung cho luồng login đặt món
                entity.HasOne(d => d.KhachHang)
                    .WithOne()
                    .HasForeignKey<TaiKhoan>(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Cấu hình bảng DanhGia
            modelBuilder.Entity<DanhGia>(entity =>
            {
                entity.HasKey(e => e.MaDanhGia);
                entity.Property(e => e.NgayDanhGia).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.DanhGias)
                    .HasForeignKey(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.MonAn)
                    .WithMany(p => p.DanhGias)
                    .HasForeignKey(d => d.MaMonAn)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Cấu hình bảng DatBanTruoc
            modelBuilder.Entity<DatBanTruoc>(entity =>
            {
                entity.HasKey(e => e.MaDatBan);
                entity.Property(e => e.TrangThai).HasDefaultValue("Pending");
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.KhachHang)
                    .WithMany()
                    .HasForeignKey(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Cấu hình bảng ThanhToan
            modelBuilder.Entity<ThanhToan>(entity =>
            {
                entity.HasKey(e => e.MaThanhToan);
                entity.Property(e => e.SoTien).HasPrecision(18, 0);
                entity.Property(e => e.NgayThanhToan).HasDefaultValueSql("GETDATE()");

                entity.HasOne(d => d.DonHang)
                    .WithMany()
                    .HasForeignKey(d => d.MaDonHang)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

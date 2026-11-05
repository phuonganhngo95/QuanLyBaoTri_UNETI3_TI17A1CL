// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: làm dbcontext
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.LoaiThietBi> LoaiThietBi { get; set; } = default!;

    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.TaiKhoan> TaiKhoan { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.KetQuaSuaChua> KetQuaSuaChua { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.LichSuaChua> LichSuaChua { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.KyThuatVien> KyThuatVien { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.NguoiYeuCau> NguoiYeuCau { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.ThietBi> ThietBi { get; set; } = default!;
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.YeuCauSuaChua> YeuCauSuaChua { get; set; } = default!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NguoiYeuCau>()
            .Property(n => n.SoDienThoai)
            .IsRequired(false);

        // ----- Unique Index (không trùng) -----
        modelBuilder.Entity<TaiKhoan>()
            .HasIndex(t => t.TenDangNhap).IsUnique();

        modelBuilder.Entity<LoaiThietBi>()
            .HasIndex(l => l.TenLoaiThietBi).IsUnique();

        modelBuilder.Entity<ThietBi>()
            .HasIndex(t => t.SoSeri).IsUnique();

        // ----- Quan hệ -----
        // TaiKhoan (1) - (0..1) NguoiYeuCau
        modelBuilder.Entity<NguoiYeuCau>()
            .HasOne(n => n.TaiKhoan)
            .WithOne(t => t.NguoiYeuCau)
            .HasForeignKey<NguoiYeuCau>(n => n.MaTaiKhoan)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NguoiYeuCau>()
            .HasIndex(n => n.MaTaiKhoan).IsUnique();

        // TaiKhoan (1) - (0..1) KyThuatVien
        modelBuilder.Entity<KyThuatVien>()
            .HasOne(k => k.TaiKhoan)
            .WithOne(t => t.KyThuatVien)
            .HasForeignKey<KyThuatVien>(k => k.MaTaiKhoan)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<KyThuatVien>()
            .HasIndex(k => k.MaTaiKhoan).IsUnique();

        // LoaiThietBi (1) - (n) ThietBi
        modelBuilder.Entity<ThietBi>()
            .HasOne(t => t.LoaiThietBi)
            .WithMany(l => l.ThietBis)
            .HasForeignKey(t => t.MaLoaiThietBi)
            .OnDelete(DeleteBehavior.Restrict);

        // NguoiYeuCau (1) - (n) YeuCauSuaChua
        modelBuilder.Entity<YeuCauSuaChua>()
            .HasOne(y => y.NguoiYeuCau)
            .WithMany(n => n.YeuCauSuaChuas)
            .HasForeignKey(y => y.MaNguoiYeuCau)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<YeuCauSuaChua>()
            .HasOne(y => y.TaiKhoanTao)
            .WithMany()
            .HasForeignKey(y => y.MaTaiKhoanTao)
            .OnDelete(DeleteBehavior.Restrict);

        // ThietBi (1) - (n) YeuCauSuaChua  (Restrict để không mất dữ liệu lịch sử sửa chữa)
        modelBuilder.Entity<YeuCauSuaChua>()
            .HasOne(y => y.ThietBi)
            .WithMany(t => t.YeuCauSuaChua)
            .HasForeignKey(y => y.MaThietBi)
            .OnDelete(DeleteBehavior.Restrict);

        // =====================================================================
        // MODULE 5: LichSuaChua và KetQuaSuaChua
        // =====================================================================

        // ----- LichSuaChua -----
        modelBuilder.Entity<LichSuaChua>(e =>
        {
            // Khóa chính
            e.HasKey(l => l.MaLich);

            // YeuCauSuaChua (1) - (0..n) LichSuaChua
            e.HasOne(l => l.YeuCauSuaChua)
                .WithMany(y => y.LichSuaChuas)
                .HasForeignKey(l => l.MaYeuCau)
                .OnDelete(DeleteBehavior.Restrict);

            // KyThuatVien (1) - (0..n) LichSuaChua
            e.HasOne(l => l.KyThuatVien)
                .WithMany(k => k.LichSuaChuas)
                .HasForeignKey(l => l.MaKyThuatVien)
                .OnDelete(DeleteBehavior.Restrict);

            // Mỗi yêu cầu chỉ có 1 lịch đang hiệu lực (chưa hủy).
            // Lịch đã hủy không bị tính, nên một yêu cầu vẫn có thể lập lại lịch sau khi hủy.
            e.HasIndex(l => l.MaYeuCau)
                .IsUnique()
                .HasFilter("[TrangThai] <> N'Đã hủy'");

            // Tăng tốc truy vấn kiểm tra trùng lịch kỹ thuật viên
            e.HasIndex(l => new { l.MaKyThuatVien, l.ThoiGianBatDau, l.ThoiGianKetThuc });

            // Ràng buộc ở mức database (lớp bảo vệ thứ hai)
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_LichSuaChua_ThoiGian",
                    "[ThoiGianKetThuc] > [ThoiGianBatDau]");
                t.HasCheckConstraint("CK_LichSuaChua_TrangThai",
                    "[TrangThai] IN (N'Đã lên lịch', N'Đã hoàn thành', N'Đã hủy')");
            });
        });

        // ----- KetQuaSuaChua -----
        modelBuilder.Entity<KetQuaSuaChua>(e =>
        {
            // Khóa chính
            e.HasKey(k => k.MaKetQua);

            // YeuCauSuaChua (1) - (0..1) KetQuaSuaChua
            e.HasOne(k => k.YeuCauSuaChua)
                .WithOne(y => y.KetQuaSuaChua)
                .HasForeignKey<KetQuaSuaChua>(k => k.MaYeuCau)
                .OnDelete(DeleteBehavior.Restrict);

            // Mỗi yêu cầu chỉ có tối đa 1 kết quả
            e.HasIndex(k => k.MaYeuCau).IsUnique();

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_KetQuaSuaChua_ChiPhi",
                    "[ChiPhiLinhKien] >= 0 AND [ChiPhiNhanCong] >= 0");
                t.HasCheckConstraint("CK_KetQuaSuaChua_KetQua",
                    "[KetQua] IN (N'Hoàn thành', N'Không sửa được')");
            });
        });

        // Index hỗ trợ kiểm tra "thiết bị đã có yêu cầu đang xử lý"
        modelBuilder.Entity<YeuCauSuaChua>()
            .HasIndex(y => new { y.MaThietBi, y.TrangThai });

        modelBuilder.Seed();
    }
}

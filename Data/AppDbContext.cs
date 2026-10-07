using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.LoaiThietBi> LoaiThietBi { get; set; } = default!;

    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.TaiKhoan> TaiKhoan { get; set; } = default!;

    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.ThietBi> ThietBi { get; set; } = default!;
    
    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.NguoiYeuCau> NguoiYeuCau
        { get; set; } = default!;

    public DbSet<QuanLyBaoTri_UNETI3_TI17A1CL.Models.YeuCauSuaChua> YeuCauSuaChua
        { get; set; } = default!;
}
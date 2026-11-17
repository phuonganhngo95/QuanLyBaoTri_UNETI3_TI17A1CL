using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class TaiKhoanRepository(AppDbContext context) : ITaiKhoanRepository
{
    public IQueryable<TaiKhoan> Query() => context.TaiKhoan.AsNoTracking();

    public Task<TaiKhoan?> FindAsync(int id) => context.TaiKhoan.FindAsync(id).AsTask();

    public Task<bool> UsernameExistsAsync(string username, int? excludeId = null) =>
        context.TaiKhoan.AnyAsync(x => x.TenDangNhap == username && (!excludeId.HasValue || x.MaTaiKhoan != excludeId.Value));

    public Task<bool> IsTechnicianAccountAsync(int id) =>
        context.KyThuatVien.AnyAsync(k => k.MaTaiKhoan == id);

    // Đồng bộ họ tên/email sang hồ sơ kỹ thuật viên (nếu tài khoản có hồ sơ KTV).
    public Task<int> SyncTechnicianProfileAsync(int maTaiKhoan, string hoTen, string email) =>
        context.KyThuatVien
            .Where(k => k.MaTaiKhoan == maTaiKhoan)
            .ExecuteUpdateAsync(s => s
                .SetProperty(k => k.HoTen, hoTen)
                .SetProperty(k => k.Email, email));

    public Task<bool> ExistsAsync(int? id) => context.TaiKhoan.AnyAsync(x => x.MaTaiKhoan == id);

    public void Add(TaiKhoan taiKhoan) => context.TaiKhoan.Add(taiKhoan);

    public void Update(TaiKhoan taiKhoan) => context.TaiKhoan.Update(taiKhoan);

    public void Remove(TaiKhoan taiKhoan) => context.TaiKhoan.Remove(taiKhoan);

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
}

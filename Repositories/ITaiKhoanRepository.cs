using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface ITaiKhoanRepository
{
    IQueryable<TaiKhoan> Query();
    Task<TaiKhoan?> FindAsync(int id);
    Task<bool> UsernameExistsAsync(string username, int? excludeId = null);
    Task<bool> IsTechnicianAccountAsync(int id);
    Task<int> SyncTechnicianProfileAsync(int maTaiKhoan, string hoTen, string email);
    Task<bool> ExistsAsync(int? id);
    void Add(TaiKhoan taiKhoan);
    void Update(TaiKhoan taiKhoan);
    void Remove(TaiKhoan taiKhoan);
    Task<int> SaveChangesAsync();
}

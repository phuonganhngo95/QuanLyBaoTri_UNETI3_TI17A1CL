using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface ILichSuaChuaRepository
{
    IQueryable<LichSuaChua> Query();
    IQueryable<YeuCauSuaChua> YeuCauQuery();
    IQueryable<KyThuatVien> KyThuatVienQuery();
    Task<PaginatedViewModel<LichSuaChua>> GetPagedAsync(string? role, int? accountId, int page, string? status = null, string sort = "newest");
    Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId);
    Task<LichSuaChua?> FindAsync(int id);
    Task<LichSuaChua?> GetWithRequestAsync(int id);
    Task<bool> HasConflictAsync(LichSuaChua schedule, int maThietBi, int? excludeId = null);
    Task<bool> HasResultAsync(int maYeuCau);
    void Add(LichSuaChua schedule);
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}

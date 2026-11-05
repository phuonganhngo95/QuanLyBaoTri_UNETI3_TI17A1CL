using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface ILichSuaChuaRepository
{
    IQueryable<LichSuaChua> Query();
    IQueryable<YeuCauSuaChua> YeuCauQuery();
    IQueryable<KyThuatVien> KyThuatVienQuery();
    Task<LichSuaChua?> FindAsync(int id);
    Task<LichSuaChua?> GetWithRequestAsync(int id);
    Task<bool> HasConflictAsync(LichSuaChua schedule, int maThietBi, int? excludeId = null);
    Task<bool> HasResultAsync(int maYeuCau);
    void Add(LichSuaChua schedule);
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}

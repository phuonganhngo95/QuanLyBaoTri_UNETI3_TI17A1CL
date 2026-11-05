using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface IKetQuaSuaChuaRepository
{
    IQueryable<KetQuaSuaChua> Query();
    Task<KetQuaSuaChua?> GetAsync(int id, bool tracking = false);
    Task<bool> ExistsForRequestAsync(int maYeuCau, int? excludeId = null);
    Task<int?> GetTechnicianIdAsync(int accountId);
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    void Add(KetQuaSuaChua result);
}

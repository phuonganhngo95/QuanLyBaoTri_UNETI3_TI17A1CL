using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface IKetQuaSuaChuaRepository
{
    Task<KetQuaSummary> GetSummaryAsync(string? role, int? accountId);
    IQueryable<KetQuaSuaChua> Query();
    Task<PaginatedViewModel<KetQuaSuaChua>> GetPagedAsync(string? sort, string? role, int? accountId, int page);
    Task<KetQuaSuaChua?> GetAsync(int id, bool tracking = false);
    Task<bool> ExistsForRequestAsync(int maYeuCau, int? excludeId = null);
    Task<int?> GetTechnicianIdAsync(int accountId);
    Task<int> SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    void Add(KetQuaSuaChua result);
}

public sealed record KetQuaSummary(int Total, int Completed, int Unrepairable, decimal TotalCost);

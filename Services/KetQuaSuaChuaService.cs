using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class KetQuaSuaChuaService(IKetQuaSuaChuaRepository repository) : IKetQuaSuaChuaService
{
    public Task<KetQuaSummary> GetSummaryAsync(string? role, int? accountId) => repository.GetSummaryAsync(role, accountId);
    public async Task<PaginatedViewModel<KetQuaSuaChua>> GetResultsAsync(string? sort, string? role, int? accountId, int page = 1)
    {
        sort = sort is "cost-asc" or "cost-desc" ? sort : "newest";
        page = Math.Max(1, page);
        var result = await repository.GetPagedAsync(sort, role, accountId, page);
        var lastPage = Math.Max(1, result.TotalPages);
        return page > lastPage
            ? await repository.GetPagedAsync(sort, role, accountId, lastPage)
            : result;
    }
}

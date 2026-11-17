using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class LichSuaChuaService(ILichSuaChuaRepository repository) : ILichSuaChuaService
{
    public async Task<PaginatedViewModel<LichSuaChua>> GetSchedulesAsync(string? role, int? accountId, int page = 1, string? status = null, string sort = "newest")
    {
        page = Math.Max(1, page);
        var result = await repository.GetPagedAsync(role, accountId, page, status, sort);
        var lastPage = Math.Max(1, result.TotalPages);
        return page > lastPage
            ? await repository.GetPagedAsync(role, accountId, lastPage, status, sort)
            : result;
    }
    public Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId) => repository.GetTechnicianByAccountAsync(accountId);
}

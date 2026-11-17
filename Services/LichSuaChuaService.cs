using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class LichSuaChuaService(ILichSuaChuaRepository repository) : ILichSuaChuaService
{
    public async Task<PaginatedViewModel<LichSuaChua>> GetSchedulesAsync(string? role, int? accountId, int page = 1)
    {
        page = Math.Max(1, page);
        var result = await repository.GetPagedAsync(role, accountId, page);
        var lastPage = Math.Max(1, result.TotalPages);
        return page > lastPage
            ? await repository.GetPagedAsync(role, accountId, lastPage)
            : result;
    }
    public Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId) => repository.GetTechnicianByAccountAsync(accountId);
}

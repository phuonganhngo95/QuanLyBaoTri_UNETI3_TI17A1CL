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

    public Task<KetQuaSuaChua?> GetDetailsAsync(int id) => repository.GetAsync(id);
    public Task<KetQuaSuaChua?> GetEditableAsync(int id) => repository.GetAsync(id, true);

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, string nguyenNhan, string cachKhacPhuc, decimal chiPhiLinhKien, decimal chiPhiNhanCong, string ketQua)
    {
        var result = await repository.GetAsync(id, true);
        if (result == null) return (false, "NOT_FOUND");
        if (ketQua == "Không sửa được") chiPhiLinhKien = chiPhiNhanCong = 0m;
        result.NguyenNhan = nguyenNhan.Trim();
        result.CachKhacPhuc = cachKhacPhuc.Trim();
        result.ChiPhiLinhKien = chiPhiLinhKien;
        result.ChiPhiNhanCong = chiPhiNhanCong;
        result.KetQua = ketQua;
        await repository.SaveChangesAsync();
        return (true, null);
    }
}

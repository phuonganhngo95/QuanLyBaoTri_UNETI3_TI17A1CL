using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface IKetQuaSuaChuaService
{
    Task<KetQuaSummary> GetSummaryAsync(string? role, int? accountId);
    Task<PaginatedViewModel<KetQuaSuaChua>> GetResultsAsync(string? sort, string? role, int? accountId, int page = 1);
    Task<KetQuaSuaChua?> GetDetailsAsync(int id);
    Task<KetQuaSuaChua?> GetEditableAsync(int id);
    Task<(bool Success, string? Error)> UpdateAsync(int id, string nguyenNhan, string cachKhacPhuc, decimal chiPhiLinhKien, decimal chiPhiNhanCong, string ketQua);
}

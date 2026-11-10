using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface ILichSuaChuaService
{
    Task<PaginatedViewModel<LichSuaChua>> GetSchedulesAsync(string? role, int? accountId, int page = 1);
    Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId);
    Task<LichSuaChua?> GetDetailsAsync(int id);
    Task<LichSuaChua?> GetForEditAsync(int id);
    Task<List<YeuCauSuaChua>> GetSchedulableRequestsAsync(int? selected = null);
    Task<List<KyThuatVien>> GetActiveTechniciansAsync();
    Task<(bool Success, string? Error)> CreateAsync(LichSuaChua schedule);
    Task<(bool Success, string? Error)> UpdateAsync(LichSuaChua input);
    Task<(bool Success, string? Error)> CancelAsync(int id);
}

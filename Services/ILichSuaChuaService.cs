using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface ILichSuaChuaService
{
    Task<PaginatedViewModel<LichSuaChua>> GetSchedulesAsync(string? role, int? accountId, int page = 1, string? status = null, string sort = "newest");
    Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId);
}

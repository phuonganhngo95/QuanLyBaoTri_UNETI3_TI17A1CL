using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface IDashboardService
{
    bool IsValidPeriod(int? year, int? month, DateTime now);
    Task<DashboardViewModel> GetDashboardAsync(int year, int month, string? query, string role, int? accountId, string userName);
    Task<List<DashboardSearchResultViewModel>> SearchAsync(string term, string role);
}

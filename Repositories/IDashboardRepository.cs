using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface IDashboardRepository
{
    Task<DashboardViewModel> GetDashboardAsync(int selectedYear, int selectedMonth, string? query, string role, int? accountId);
    Task<List<DashboardSearchResultViewModel>> SearchAsync(string term, string role);
}

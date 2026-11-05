using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public bool IsValidPeriod(int? year, int? month, DateTime now) =>
        (!year.HasValue || year.Value >= 1900 && year.Value <= now.Year + 5) &&
        (!month.HasValue || month.Value is >= 1 and <= 12);
    public Task<DashboardViewModel> GetDashboardAsync(int year, int month, string? query, string role) => repository.GetDashboardAsync(year, month, query, role);
    public Task<List<DashboardSearchResultViewModel>> SearchAsync(string term, string role) => repository.SearchAsync(term, role);
}

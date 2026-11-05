using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class ThongKeService(IThongKeRepository repository) : IThongKeService
{
    public Task<List<int>> GetAvailableYearsAsync() => repository.GetAvailableYearsAsync();
    public Task<ThongKeViewModel> GetStatisticsAsync(int? year) => repository.GetStatisticsAsync(year ?? DateTime.Now.Year);
}

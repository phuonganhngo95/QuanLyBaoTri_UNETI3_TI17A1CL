using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface IThongKeService
{
    Task<List<int>> GetAvailableYearsAsync();
    Task<ThongKeViewModel> GetStatisticsAsync(int? year);
}

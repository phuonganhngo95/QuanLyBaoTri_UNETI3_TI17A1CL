using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface IThongKeRepository
{
    Task<List<int>> GetAvailableYearsAsync();
    Task<ThongKeViewModel> GetStatisticsAsync(int selectedYear);
}

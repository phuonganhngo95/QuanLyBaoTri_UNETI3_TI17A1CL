using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories
{
    public interface ITiepNhanYeuCauRepository
    {
        IQueryable<YeuCauSuaChua> GetQueryableYeuCau();
        Task<YeuCauSuaChua?> GetByIdWithDetailsAsync(int maYeuCau);
        Task<int> CountSoLanSuaThanhCongAsync(int maThietBi, DateTime fromDate);
        Task<Dictionary<string, int>> GetTaiCongViecKyThuatVienAsync();
        Task<List<LoaiThietBi>> GetDanhSachLoaiThietBiAsync();
        Task SaveChangesAsync();
    }
}

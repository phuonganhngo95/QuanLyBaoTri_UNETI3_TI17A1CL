using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public interface IKetQuaSuaChuaService
{
    Task<List<KetQuaSuaChua>> GetResultsAsync(string? sort, string? role, int? accountId);
    Task<KetQuaSuaChua?> GetDetailsAsync(int id);
    Task<KetQuaSuaChua?> GetEditableAsync(int id);
    Task<(bool Success, string? Error)> UpdateAsync(int id, string nguyenNhan, string cachKhacPhuc, decimal chiPhiLinhKien, decimal chiPhiNhanCong, string ketQua);
}

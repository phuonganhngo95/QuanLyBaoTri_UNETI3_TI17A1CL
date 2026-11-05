using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class KetQuaSuaChuaService(IKetQuaSuaChuaRepository repository) : IKetQuaSuaChuaService
{
    public async Task<List<KetQuaSuaChua>> GetResultsAsync(string? sort, string? role, int? accountId)
    {
        var query = repository.Query();
        if (role == "Kỹ thuật viên")
        {
            var technicianId = accountId.HasValue ? await repository.GetTechnicianIdAsync(accountId.Value) : null;
            if (!technicianId.HasValue) return [];
            query = query.Where(k => k.YeuCauSuaChua!.LichSuaChuas.Any(l => l.MaKyThuatVien == technicianId.Value));
        }
        else if (role is not ("Admin" or "Điều phối kỹ thuật"))
            query = query.Where(k => k.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == accountId);
        return await (sort switch
        {
            "cost-asc" => query.OrderBy(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            "cost-desc" => query.OrderByDescending(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            _ => query.OrderByDescending(k => k.NgayCapNhat)
        }).ToListAsync();
    }

    public Task<KetQuaSuaChua?> GetDetailsAsync(int id) => repository.GetAsync(id);
    public Task<KetQuaSuaChua?> GetEditableAsync(int id) => repository.GetAsync(id, true);

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, string nguyenNhan, string cachKhacPhuc, decimal chiPhiLinhKien, decimal chiPhiNhanCong, string ketQua)
    {
        var result = await repository.GetAsync(id, true);
        if (result == null) return (false, "NOT_FOUND");
        if (ketQua == "Không sửa được") chiPhiLinhKien = chiPhiNhanCong = 0m;
        result.NguyenNhan = nguyenNhan.Trim();
        result.CachKhacPhuc = cachKhacPhuc.Trim();
        result.ChiPhiLinhKien = chiPhiLinhKien;
        result.ChiPhiNhanCong = chiPhiNhanCong;
        result.KetQua = ketQua;
        await repository.SaveChangesAsync();
        return (true, null);
    }
}

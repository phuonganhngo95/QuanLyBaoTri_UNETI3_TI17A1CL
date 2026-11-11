using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class KetQuaSuaChuaRepository(AppDbContext context) : IKetQuaSuaChuaRepository
{
    public async Task<KetQuaSummary> GetSummaryAsync(string? role, int? accountId)
    {
        var query = Query();
        if (role == "Kỹ thuật viên")
        {
            var technicianId = accountId.HasValue ? await GetTechnicianIdAsync(accountId.Value) : null;
            if (!technicianId.HasValue) return new KetQuaSummary(0, 0, 0, 0m);
            query = query.Where(k => k.YeuCauSuaChua!.LichSuaChuas.Any(l => l.MaKyThuatVien == technicianId.Value));
        }
        else if (role is not ("Admin" or "Điều phối kỹ thuật"))
            query = query.Where(k => k.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == accountId);

        var total = await query.CountAsync();
        var completed = await query.CountAsync(k => k.KetQua == "Hoàn thành");
        var unrepairable = await query.CountAsync(k => k.KetQua == "Không sửa được");
        var cost = await query.SumAsync(k => (decimal?)k.ChiPhiLinhKien + k.ChiPhiNhanCong) ?? 0m;
        return new KetQuaSummary(total, completed, unrepairable, cost);
    }
    public IQueryable<KetQuaSuaChua> Query() => context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).AsNoTracking();
    public async Task<PaginatedViewModel<KetQuaSuaChua>> GetPagedAsync(string? sort, string? role, int? accountId, int page)
    {
        var query = Query();
        if (role == "Kỹ thuật viên")
        {
            var technicianId = accountId.HasValue
                ? await GetTechnicianIdAsync(accountId.Value)
                : null;
            if (!technicianId.HasValue)
                return new PaginatedViewModel<KetQuaSuaChua> { CurrentPage = page, PageSize = 6 };
            query = query.Where(k => k.YeuCauSuaChua!.LichSuaChuas.Any(l => l.MaKyThuatVien == technicianId.Value));
        }
        else if (role is not ("Admin" or "Điều phối kỹ thuật"))
            query = query.Where(k => k.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == accountId);

        var total = await query.CountAsync();
        var ordered = sort switch
        {
            "cost-asc" => query.OrderBy(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            "cost-desc" => query.OrderByDescending(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            _ => query.OrderByDescending(k => k.NgayCapNhat)
        };
        var items = await ordered.Skip((page - 1) * 6).Take(6).ToListAsync();
        return new PaginatedViewModel<KetQuaSuaChua>
        {
            Items = items,
            CurrentPage = page,
            PageSize = 6,
            TotalRecords = total
        };
    }
    public Task<KetQuaSuaChua?> GetAsync(int id, bool tracking = false)
    {
        var query = context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.LichSuaChuas);
        return (tracking ? query : query.AsNoTracking()).FirstOrDefaultAsync(k => k.MaKetQua == id);
    }
    public Task<bool> ExistsForRequestAsync(int maYeuCau, int? excludeId = null) => context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == maYeuCau && k.MaKetQua != excludeId);
    public Task<int?> GetTechnicianIdAsync(int accountId) => context.KyThuatVien.Where(k => k.MaTaiKhoan == accountId).Select(k => (int?)k.MaKyThuatVien).FirstOrDefaultAsync();
    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
    public Task<IDbContextTransaction> BeginTransactionAsync() => context.Database.BeginTransactionAsync();
    public void Add(KetQuaSuaChua result) => context.KetQuaSuaChua.Add(result);
}

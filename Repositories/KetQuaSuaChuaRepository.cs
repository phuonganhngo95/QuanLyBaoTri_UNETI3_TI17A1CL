using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class KetQuaSuaChuaRepository(AppDbContext context) : IKetQuaSuaChuaRepository
{
    public IQueryable<KetQuaSuaChua> Query() => context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).AsNoTracking();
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

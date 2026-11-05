using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class LichSuaChuaRepository(AppDbContext context) : ILichSuaChuaRepository
{
    public IQueryable<LichSuaChua> Query() => context.LichSuaChua
        .Include(l => l.KyThuatVien)
        .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
        .AsNoTracking();

    public IQueryable<YeuCauSuaChua> YeuCauQuery() => context.YeuCauSuaChua;
    public IQueryable<KyThuatVien> KyThuatVienQuery() => context.KyThuatVien;
    public Task<LichSuaChua?> FindAsync(int id) => context.LichSuaChua.FindAsync(id).AsTask();

    public Task<LichSuaChua?> GetWithRequestAsync(int id) => context.LichSuaChua
        .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
        .Include(l => l.KyThuatVien)
        .FirstOrDefaultAsync(l => l.MaLich == id);

    public Task<bool> HasConflictAsync(LichSuaChua schedule, int maThietBi, int? excludeId = null) => context.LichSuaChua
        .AnyAsync(x => x.TrangThai != "Đã hủy" && x.MaLich != excludeId &&
            x.ThoiGianBatDau < schedule.ThoiGianKetThuc && x.ThoiGianKetThuc > schedule.ThoiGianBatDau &&
            (x.MaKyThuatVien == schedule.MaKyThuatVien || x.YeuCauSuaChua!.MaThietBi == maThietBi));

    public Task<bool> HasResultAsync(int maYeuCau) => context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == maYeuCau);
    public void Add(LichSuaChua schedule) => context.LichSuaChua.Add(schedule);
    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
    public Task<IDbContextTransaction> BeginTransactionAsync() => context.Database.BeginTransactionAsync();
}

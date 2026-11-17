using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class LichSuaChuaRepository(AppDbContext context) : ILichSuaChuaRepository
{
    public IQueryable<LichSuaChua> Query() => context.LichSuaChua
        .Include(l => l.KyThuatVien)
        .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
        .AsNoTracking();

    public IQueryable<YeuCauSuaChua> YeuCauQuery() => context.YeuCauSuaChua;
    public IQueryable<KyThuatVien> KyThuatVienQuery() => context.KyThuatVien;
    public async Task<PaginatedViewModel<LichSuaChua>> GetPagedAsync(string? role, int? accountId, int page, string? status = null, string sort = "newest")
    {
        var query = Query();
        if (role == "Kỹ thuật viên")
            query = query.Where(l => l.KyThuatVien!.MaTaiKhoan == accountId);
        else if (role is not ("Admin" or "Điều phối kỹ thuật"))
            query = query.Where(l => l.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == accountId);

        if (status is "Đã lên lịch" or "Đã hoàn thành" or "Đã hủy")
            query = query.Where(l => l.TrangThai == status);

        var total = await query.CountAsync();
        var orderedQuery = sort == "oldest"
            ? query.OrderBy(l => l.ThoiGianBatDau)
            : query.OrderByDescending(l => l.ThoiGianBatDau);
        var items = await orderedQuery
            .Skip((page - 1) * 6).Take(6).ToListAsync();
        return new PaginatedViewModel<LichSuaChua>
        {
            Items = items,
            CurrentPage = page,
            PageSize = 6,
            TotalRecords = total
        };
    }
    public Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId) => context.KyThuatVien
        .AsNoTracking().FirstOrDefaultAsync(k => k.MaTaiKhoan == accountId);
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

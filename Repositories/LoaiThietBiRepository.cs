using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class LoaiThietBiRepository(AppDbContext context) : ILoaiThietBiRepository
{
    public IQueryable<LoaiThietBi> Query() => context.LoaiThietBi.AsNoTracking();

    public Task<LoaiThietBi?> FindAsync(int id) => context.LoaiThietBi.FindAsync(id).AsTask();

    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        context.LoaiThietBi.AnyAsync(x => x.TenLoaiThietBi == name && (!excludeId.HasValue || x.MaLoaiThietBi != excludeId.Value));

    public Task<bool> HasDevicesAsync(int id) => context.ThietBi.AnyAsync(x => x.MaLoaiThietBi == id);

    public Task<bool> ExistsAsync(int? id) => context.LoaiThietBi.AnyAsync(x => x.MaLoaiThietBi == id);

    public void Add(LoaiThietBi loaiThietBi) => context.LoaiThietBi.Add(loaiThietBi);

    public void Update(LoaiThietBi loaiThietBi) => context.LoaiThietBi.Update(loaiThietBi);

    public void Remove(LoaiThietBi loaiThietBi) => context.LoaiThietBi.Remove(loaiThietBi);

    public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
}

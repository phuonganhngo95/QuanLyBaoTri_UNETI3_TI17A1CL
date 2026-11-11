using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public interface ILoaiThietBiRepository
{
    IQueryable<LoaiThietBi> Query();
    Task<LoaiThietBi?> FindAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> HasDevicesAsync(int id);
    Task<bool> ExistsAsync(int? id);
    void Add(LoaiThietBi loaiThietBi);
    void Update(LoaiThietBi loaiThietBi);
    void Remove(LoaiThietBi loaiThietBi);
    Task<int> SaveChangesAsync();
}

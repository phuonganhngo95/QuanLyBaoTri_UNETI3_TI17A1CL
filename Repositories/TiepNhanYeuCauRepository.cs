using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories
{
    public class TiepNhanYeuCauRepository : ITiepNhanYeuCauRepository
    {
        private readonly AppDbContext _context;

        public TiepNhanYeuCauRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy Queryable để Service có thể áp dụng filter, sort, paging
        public IQueryable<YeuCauSuaChua> GetQueryableYeuCau()
        {
            return _context.YeuCauSuaChua
                .Include(y => y.NguoiYeuCau)
                .Include(y => y.ThietBi)
                    .ThenInclude(t => t.LoaiThietBi)
                .AsNoTracking();
        }

        // Lấy chi tiết yêu cầu kèm Navigation Properties để kiểm tra điều kiện xét duyệt
        public async Task<YeuCauSuaChua?> GetByIdWithDetailsAsync(int maYeuCau)
        {
            return await _context.YeuCauSuaChua
                .Include(y => y.NguoiYeuCau)
                .Include(y => y.ThietBi)
                    .ThenInclude(t => t.LoaiThietBi)
                .FirstOrDefaultAsync(y => y.MaYeuCau == maYeuCau);
        }

        // Đếm số lần thiết bị hoàn thành sửa chữa từ mốc thời gian (LINQ Count)
        public async Task<int> CountSoLanSuaThanhCongAsync(int maThietBi, DateTime fromDate)
        {
            return await _context.YeuCauSuaChua
                .CountAsync(y => y.MaThietBi == maThietBi
                              && y.TrangThai == "Hoàn thành"
                              && y.NgayXuLy >= fromDate);
        }

        // Thống kê số công việc đang xử lý (Chờ sửa chữa) của từng kỹ thuật viên (LINQ GroupBy)
        public async Task<Dictionary<string, int>> GetTaiCongViecKyThuatVienAsync()
        {
            return await _context.LichSuaChua
                .Where(l => l.TrangThai == "Đã lên lịch" && l.YeuCauSuaChua.TrangThai == "Chờ sửa chữa")
                .GroupBy(l => l.KyThuatVien)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        public async Task<List<LoaiThietBi>> GetDanhSachLoaiThietBiAsync()
        {
            return await _context.LoaiThietBi
                .Where(l => l.TrangThai == "Hoạt động" || l.TrangThai == "Đang sử dụng")
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

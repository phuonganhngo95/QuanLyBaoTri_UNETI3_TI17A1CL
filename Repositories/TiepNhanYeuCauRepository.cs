// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Truy vấn LINQ cho danh sách, chi tiết, xét duyệt yêu cầu;
// đếm công việc đang xử lý của kỹ thuật viên và số lần sửa chữa của thiết bị
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;
using QuanLyBaoTri_UNETI3_TI17A1CL.Constants;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories
{
    public class TiepNhanYeuCauRepository : ITiepNhanYeuCauRepository
    {
        private readonly AppDbContext _context;

        public TiepNhanYeuCauRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy Queryable để Service áp dụng tìm kiếm, lọc, sắp xếp, phân trang trên SQL
        public IQueryable<YeuCauSuaChua> GetQueryableYeuCau()
        {
            return _context.YeuCauSuaChua
                .Include(y => y.NguoiYeuCau)
                .Include(y => y.TaiKhoanTao)
                .Include(y => y.ThietBi)
                    .ThenInclude(t => t.LoaiThietBi)
                .AsNoTracking();
        }

        // Yêu cầu + người yêu cầu + thiết bị để kiểm tra điều kiện tiếp nhận
        public async Task<YeuCauSuaChua?> GetByIdWithDetailsAsync(int maYeuCau)
        {
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .Include(y => y.NguoiYeuCau).ThenInclude(n => n!.TaiKhoan)
                .Include(y => y.TaiKhoanTao)
                .Include(y => y.ThietBi).ThenInclude(t => t.LoaiThietBi)
                .FirstOrDefaultAsync(y => y.MaYeuCau == maYeuCau);
        }

        public async Task<YeuCauSuaChua?> GetChiTietAsync(int maYeuCau)
        {
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .Include(y => y.NguoiYeuCau).ThenInclude(n => n!.TaiKhoan)
                .Include(y => y.TaiKhoanTao)
                .Include(y => y.ThietBi).ThenInclude(t => t.LoaiThietBi)
                .Include(y => y.LichSuaChuas).ThenInclude(l => l.KyThuatVien)
                .Include(y => y.KetQuaSuaChua)
                .AsSplitQuery()
                .FirstOrDefaultAsync(y => y.MaYeuCau == maYeuCau);
        }

        public async Task<List<LichSuThietBiItem>> GetLichSuThietBiAsync(int maThietBi, int loaiTruMaYeuCau, int soLuong)
        {
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .Where(y => y.MaThietBi == maThietBi && y.MaYeuCau != loaiTruMaYeuCau)
                .OrderByDescending(y => y.NgayGui)
                .Take(soLuong)
                .Select(y => new LichSuThietBiItem
                {
                    MaYeuCau = y.MaYeuCau,
                    NgayGui = y.NgayGui,
                    LoaiYeuCau = y.LoaiYeuCau,
                    TrangThai = y.TrangThai,
                    NguyenNhan = y.KetQuaSuaChua != null ? y.KetQuaSuaChua.NguyenNhan : null,
                    KetQua = y.KetQuaSuaChua != null ? y.KetQuaSuaChua.KetQua : null,
                    TongChiPhi = y.KetQuaSuaChua != null
                        ? y.KetQuaSuaChua.ChiPhiLinhKien + y.KetQuaSuaChua.ChiPhiNhanCong
                        : (decimal?)null
                })
                .ToListAsync();
        }

        public async Task<List<LoaiThietBi>> GetDanhSachLoaiThietBiAsync()
        {
            return await _context.LoaiThietBi
                .AsNoTracking()
                .OrderBy(l => l.TenLoaiThietBi)
                .ToListAsync();
        }

        // Thống kê nhanh: số yêu cầu theo từng trạng thái (GroupBy + Count trên SQL)
        public async Task<Dictionary<string, int>> DemYeuCauTheoTrangThaiAsync()
        {
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .GroupBy(y => y.TrangThai)
                .Select(g => new { TrangThai = g.Key, So = g.Count() })
                .ToDictionaryAsync(x => x.TrangThai, x => x.So);
        }

        // Yêu cầu Khẩn cấp còn đang xử lý (chưa có trạng thái cuối)
        public async Task<int> DemKhanCapDangXuLyAsync()
        {
            var dangXuLy = HangSoNghiepVu.TrangThaiYeuCau.DangXuLy;
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .CountAsync(y => y.MucDoUuTien == HangSoNghiepVu.MucUuTien.KhanCap
                              && dangXuLy.Contains(y.TrangThai));
        }

        // Thiết bị hỏng lặp lại: đếm yêu cầu có kết quả "Hoàn thành" trong 12 tháng gần nhất
        public async Task<int> CountSoLanSuaThanhCongAsync(int maThietBi, DateTime fromDate)
        {
            var denNgay = DateTime.Now;
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .CountAsync(y => y.MaThietBi == maThietBi
                              && y.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.HoanThanh
                              && y.KetQuaSuaChua != null
                              && y.KetQuaSuaChua.KetQua == HangSoNghiepVu.KetQuaSuaChua.HoanThanh
                              && y.KetQuaSuaChua.NgayCapNhat >= fromDate
                              && y.KetQuaSuaChua.NgayCapNhat <= denNgay);
        }

        public async Task<Dictionary<int, int>> CountSoLanSuaThanhCongTheoThietBiAsync(IEnumerable<int> maThietBis, DateTime fromDate)
        {
            var ids = maThietBis.Distinct().ToList();
            if (ids.Count == 0) return new Dictionary<int, int>();
            var denNgay = DateTime.Now;

            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .Where(y => ids.Contains(y.MaThietBi)
                         && y.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.HoanThanh
                         && y.KetQuaSuaChua != null
                         && y.KetQuaSuaChua.KetQua == HangSoNghiepVu.KetQuaSuaChua.HoanThanh
                         && y.KetQuaSuaChua.NgayCapNhat >= fromDate
                         && y.KetQuaSuaChua.NgayCapNhat <= denNgay)
                .GroupBy(y => y.MaThietBi)
                .Select(g => new { MaThietBi = g.Key, So = g.Count() })
                .ToDictionaryAsync(x => x.MaThietBi, x => x.So);
        }

        public async Task<List<ThietBiHongLapItem>> GetThietBiHongLapAsync(DateTime fromDate, int soLuong)
        {
            var denNgay = DateTime.Now;
            return await _context.YeuCauSuaChua
                .AsNoTracking()
                .Where(y => y.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.HoanThanh
                         && y.KetQuaSuaChua != null
                         && y.KetQuaSuaChua.KetQua == HangSoNghiepVu.KetQuaSuaChua.HoanThanh
                         && y.KetQuaSuaChua.NgayCapNhat >= fromDate
                         && y.KetQuaSuaChua.NgayCapNhat <= denNgay)
                .GroupBy(y => new
                {
                    y.MaThietBi,
                    y.ThietBi.TenThietBi,
                    y.ThietBi.SoSeri,
                    y.ThietBi.DonViQuanLy,
                    y.ThietBi.TrangThai
                })
                .Select(g => new ThietBiHongLapItem
                {
                    MaThietBi = g.Key.MaThietBi,
                    TenThietBi = g.Key.TenThietBi,
                    SoSeri = g.Key.SoSeri,
                    DonViQuanLy = g.Key.DonViQuanLy,
                    TrangThaiThietBi = g.Key.TrangThai,
                    SoLanSuaChuaHoanThanh = g.Count()
                })
                .OrderByDescending(x => x.SoLanSuaChuaHoanThanh)
                .ThenBy(x => x.TenThietBi)
                .Take(soLuong)
                .ToListAsync();
        }

        // Tải công việc kỹ thuật viên: số yêu cầu đang "Chờ sửa chữa" có lịch hiệu lực
        public async Task<int> CountCongViecDangXuLyAsync(int maKyThuatVien)
        {
            return await _context.LichSuaChua
                .AsNoTracking()
                .Where(l => l.MaKyThuatVien == maKyThuatVien
                         && l.TrangThai == HangSoNghiepVu.TrangThaiLich.DaLenLich
                         && l.YeuCauSuaChua!.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua)
                .Select(l => l.MaYeuCau)
                .Distinct()
                .CountAsync();
        }

        public async Task<Dictionary<int, int>> GetTaiCongViecKyThuatVienAsync()
        {
            return await _context.LichSuaChua
                .AsNoTracking()
                .Where(l => l.TrangThai == HangSoNghiepVu.TrangThaiLich.DaLenLich
                         && l.YeuCauSuaChua!.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua)
                .GroupBy(l => l.MaKyThuatVien)
                .Select(g => new { MaKyThuatVien = g.Key, So = g.Select(x => x.MaYeuCau).Distinct().Count() })
                .ToDictionaryAsync(x => x.MaKyThuatVien, x => x.So);
        }

        public async Task<Dictionary<int, int>> GetSoLichDaHoanThanhAsync()
        {
            return await _context.LichSuaChua
                .AsNoTracking()
                .Where(l => l.TrangThai == HangSoNghiepVu.TrangThaiLich.DaHoanThanh)
                .GroupBy(l => l.MaKyThuatVien)
                .Select(g => new { MaKyThuatVien = g.Key, So = g.Count() })
                .ToDictionaryAsync(x => x.MaKyThuatVien, x => x.So);
        }

        public async Task<Dictionary<int, DateTime>> GetLichGanNhatAsync()
        {
            return await _context.LichSuaChua
                .AsNoTracking()
                .Where(l => l.TrangThai == HangSoNghiepVu.TrangThaiLich.DaLenLich
                         && l.YeuCauSuaChua!.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua
                         && l.ThoiGianBatDau >= DateTime.Now)
                .GroupBy(l => l.MaKyThuatVien)
                .Select(g => new { MaKyThuatVien = g.Key, GanNhat = g.Min(x => x.ThoiGianBatDau) })
                .ToDictionaryAsync(x => x.MaKyThuatVien, x => x.GanNhat);
        }

        public async Task<List<KyThuatVien>> GetTatCaKyThuatVienAsync()
        {
            return await _context.KyThuatVien
                .AsNoTracking()
                .Include(k => k.TaiKhoan)
                .Where(k => (k.TrangThai == "Hoạt động"
                             && k.TaiKhoan != null
                             && k.TaiKhoan.TrangThai == "Hoạt động"
                             && k.TaiKhoan.VaiTro == "Kỹ thuật viên") || k.LichSuaChuas.Any(l =>
                    l.TrangThai == HangSoNghiepVu.TrangThaiLich.DaLenLich &&
                    l.YeuCauSuaChua!.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua))
                .OrderBy(k => k.HoTen)
                .ToListAsync();
        }

        public Task<KyThuatVien?> GetKyThuatVienAsync(int maKyThuatVien)
            => _context.KyThuatVien.AsNoTracking().FirstOrDefaultAsync(k => k.MaKyThuatVien == maKyThuatVien);

        // Ghi trạng thái: điều kiện nằm trong câu UPDATE nên hai người bấm cùng lúc chỉ một người thành công
        public async Task<int> CapNhatTrangThaiAsync(int maYeuCau, string trangThaiCu, string trangThaiMoi,
            string nhanXet, DateTime ngayXuLy, bool chiKhiChuaXet)
        {
            var q = _context.YeuCauSuaChua
                .Where(y => y.MaYeuCau == maYeuCau && y.TrangThai == trangThaiCu);

            if (chiKhiChuaXet)
                q = q.Where(y => y.NgayXuLy == null);

            // Kiểm tra lần cuối ngay trong câu UPDATE để tránh tiếp nhận nếu thiết bị,
            // hồ sơ hoặc tài khoản đã bị khóa/thay đổi sau khi Service đọc dữ liệu.
            if (trangThaiMoi == HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan)
            {
                var homNay = DateTime.Today;
                q = q.Where(y =>
                    y.ThietBi != null && y.ThietBi.TrangThai == HangSoNghiepVu.TrangThaiThietBi.DangSuDung &&
                    // Có hồ sơ người yêu cầu: hồ sơ + tài khoản phải hoạt động.
                    // Yêu cầu do Admin tạo hộ (không có hồ sơ): tài khoản người tạo phải hoạt động.
                    ((y.NguoiYeuCau != null &&
                      y.NguoiYeuCau.TrangThai == HangSoNghiepVu.TrangThaiHoatDong.HoatDong &&
                      y.NguoiYeuCau.TaiKhoan != null &&
                      y.NguoiYeuCau.TaiKhoan.TrangThai == HangSoNghiepVu.TrangThaiHoatDong.HoatDong) ||
                     (y.NguoiYeuCau == null &&
                      y.TaiKhoanTao != null &&
                      y.TaiKhoanTao.TrangThai == HangSoNghiepVu.TrangThaiHoatDong.HoatDong)) &&
                    (y.LoaiYeuCau != HangSoNghiepVu.LoaiYeuCau.BaoHanh ||
                     (y.ThietBi.HanBaoHanh.HasValue && y.ThietBi.HanBaoHanh.Value >= homNay)));
            }

            return await q.ExecuteUpdateAsync(s => s
                .SetProperty(y => y.TrangThai, trangThaiMoi)
                .SetProperty(y => y.NgayXuLy, ngayXuLy)
                .SetProperty(y => y.NhanXetTiepNhan, nhanXet));
        }
    }
}

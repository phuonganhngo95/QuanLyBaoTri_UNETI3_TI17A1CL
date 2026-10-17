using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class ThongKeController : Controller
{
    private readonly AppDbContext _context;

    public ThongKeController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return Forbid();
        var model = new ThongKeViewModel();

        model.CacNhom.Add(await TaoNhom("1. Số thiết bị theo loại thiết bị", "Số thiết bị",
            _context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi)
                .Select(x => new ThongKeMucViewModel { Nhan = x.TenLoaiThietBi, GiaTri = x.ThietBis.Count() })));
        model.CacNhom.Add(await TaoNhom("2. Số yêu cầu sửa chữa theo thiết bị", "Số yêu cầu",
            _context.ThietBi.AsNoTracking().OrderBy(x => x.TenThietBi)
                .Select(x => new ThongKeMucViewModel { Nhan = x.TenThietBi + " (" + x.SoSeri + ")", GiaTri = x.YeuCauSuaChua.Count() })));
        model.CacNhom.Add(await TaoNhom("3. Số yêu cầu theo trạng thái", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking().GroupBy(x => x.TrangThai).OrderBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        model.CacNhom.Add(await TaoNhom("4. Số yêu cầu theo mức độ ưu tiên", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking().GroupBy(x => x.MucDoUuTien).OrderBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        model.CacNhom.Add(await TaoNhom("5. Thiết bị có yêu cầu hỏng nhiều nhất (tối đa 10)", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking()
                .GroupBy(y => new { y.MaThietBi, y.ThietBi.TenThietBi, y.ThietBi.SoSeri })
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key.TenThietBi + " (" + g.Key.SoSeri + ")", GiaTri = g.Count() })
                .OrderByDescending(x => x.GiaTri).ThenBy(x => x.Nhan).Take(10)));
        var equipmentTypes = await _context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi)
            .Select(x => new { x.MaLoaiThietBi, x.TenLoaiThietBi }).ToListAsync();
        var completedGroups = await (
            from request in _context.YeuCauSuaChua.AsNoTracking()
            join device in _context.ThietBi.AsNoTracking() on request.MaThietBi equals device.MaThietBi
            join type in _context.LoaiThietBi.AsNoTracking() on device.MaLoaiThietBi equals type.MaLoaiThietBi
            where request.TrangThai == "Hoàn thành"
            group request.MaYeuCau by new { type.MaLoaiThietBi, type.TenLoaiThietBi } into g
            select new { g.Key.MaLoaiThietBi, Count = g.Count() }).ToListAsync();
        var completedLookup = completedGroups.ToDictionary(x => x.MaLoaiThietBi, x => x.Count);
        model.CacNhom.Add(TaoNhomTuDanhSach("6. Yêu cầu hoàn thành theo loại thiết bị", "Yêu cầu hoàn thành", "so",
            equipmentTypes.Select(x => new ThongKeMucViewModel
            {
                Nhan = x.TenLoaiThietBi,
                GiaTri = completedLookup.TryGetValue(x.MaLoaiThietBi, out var count) ? count : 0
            }).ToList()));

        var requestMonths = await _context.YeuCauSuaChua.AsNoTracking()
            .GroupBy(y => new { y.NgayGui.Year, y.NgayGui.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Year).ThenBy(x => x.Month).ToListAsync();
        model.CacNhom.Add(TaoNhomTuDanhSach("7. Yêu cầu gửi theo tháng", "Số yêu cầu", "so",
            requestMonths.Select(x => new ThongKeMucViewModel { Nhan = $"{x.Month:D2}/{x.Year}", GiaTri = x.Count }).ToList()));

        var scheduleMonths = await _context.LichSuaChua.AsNoTracking()
            .Where(l => l.TrangThai != "Đã hủy")
            .GroupBy(l => new { l.ThoiGianBatDau.Year, l.ThoiGianBatDau.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Year).ThenBy(x => x.Month).ToListAsync();
        model.CacNhom.Add(TaoNhomTuDanhSach("8. Lịch theo tháng hoạt động dự kiến (tháng bắt đầu; không gồm lịch hủy)", "Số lịch", "so",
            scheduleMonths.Select(x => new ThongKeMucViewModel { Nhan = $"{x.Month:D2}/{x.Year}", GiaTri = x.Count }).ToList()));

        var costGroups = await (
            from result in _context.KetQuaSuaChua.AsNoTracking()
            join request in _context.YeuCauSuaChua.AsNoTracking() on result.MaYeuCau equals request.MaYeuCau
            join device in _context.ThietBi.AsNoTracking() on request.MaThietBi equals device.MaThietBi
            group new { device.MaLoaiThietBi, result.ChiPhiLinhKien, result.ChiPhiNhanCong } by device.MaLoaiThietBi into g
            select new { MaLoaiThietBi = g.Key, Tong = g.Sum(x => x.ChiPhiLinhKien + x.ChiPhiNhanCong) })
            .ToListAsync();
        var costLookup = costGroups.ToDictionary(x => x.MaLoaiThietBi, x => x.Tong);
        var costsByType = equipmentTypes.Select(x => new ThongKeMucViewModel
        {
            Nhan = x.TenLoaiThietBi,
            GiaTri = costLookup.TryGetValue(x.MaLoaiThietBi, out var cost) ? cost : 0m
        }).ToList();
        model.CacNhom.Add(TaoNhomTuDanhSach("9. Chi phí sửa chữa theo loại thiết bị", "Tổng chi phí", "tien", costsByType));

        var averageDaysByPriority = await (
            from request in _context.YeuCauSuaChua.AsNoTracking()
            join result in _context.KetQuaSuaChua.AsNoTracking() on request.MaYeuCau equals result.MaYeuCau
            where result.NgayCapNhat >= request.NgayGui
            group EF.Functions.DateDiffMinute(request.NgayGui, result.NgayCapNhat) by request.MucDoUuTien into g
            orderby g.Key
            select new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Average(minutes => (decimal)minutes) / 1440m })
            .ToListAsync();
        model.CacNhom.Add(TaoNhomTuDanhSach("10. Thời gian xử lý trung bình theo mức ưu tiên", "Thời gian trung bình", "ngay", averageDaysByPriority));

        var requestsWithResult = await _context.YeuCauSuaChua
            .CountAsync(y => _context.KetQuaSuaChua.Any(k => k.MaYeuCau == y.MaYeuCau));
        var successfulResults = await _context.KetQuaSuaChua.CountAsync(k => k.KetQua == "Hoàn thành");
        var successRate = requestsWithResult == 0 ? 0m : (decimal)successfulResults / requestsWithResult;
        model.CacNhom.Add(TaoNhomTuDanhSach("11. Tỷ lệ thành công trong các yêu cầu có kết quả", "Tỷ lệ", "phantram",
            new List<ThongKeMucViewModel>
            {
                new() { Nhan = $"Hoàn thành / có kết quả ({successfulResults}/{requestsWithResult})", GiaTri = successRate }
            }));

        model.CacNhom.Add(await TaoNhom("12. Số công việc theo kỹ thuật viên (không gồm lịch hủy)", "Số công việc",
            _context.LichSuaChua.AsNoTracking().Where(l => l.TrangThai != "Đã hủy")
                .GroupBy(l => l.KyThuatVien).OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        return View(model);
    }

    private static async Task<ThongKeNhomViewModel> TaoNhom(string title, string valueLabel, IQueryable<ThongKeMucViewModel> query) =>
        new() { TieuDe = title, TenCotGiaTri = valueLabel, DuLieu = await query.ToListAsync() };

    private static ThongKeNhomViewModel TaoNhomTuDanhSach(string title, string valueLabel, string valueKind, List<ThongKeMucViewModel> data) =>
        new() { TieuDe = title, TenCotGiaTri = valueLabel, KieuGiaTri = valueKind, DuLieu = data };
}

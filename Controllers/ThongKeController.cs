using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class ThongKeController : Controller
{
    private readonly AppDbContext _context;

    public ThongKeController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int? year)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return Forbid();
        var model = new ThongKeViewModel();
        // Determine available years from requests, schedules, and results
        var yearsQuery1 = _context.YeuCauSuaChua.Select(y => y.NgayGui.Year);
        var yearsQuery2 = _context.LichSuaChua.Select(l => l.ThoiGianBatDau.Year);
        var yearsQuery3 = _context.KetQuaSuaChua.Select(k => k.NgayCapNhat.Year);
        var availableYears = await yearsQuery1.Union(yearsQuery2).Union(yearsQuery3).Where(y => y != null).Distinct().OrderByDescending(y => y).ToListAsync();
        if (!availableYears.Any()) availableYears = new List<int> { DateTime.Now.Year };
        model.AvailableYears = availableYears;
        var selectedYear = year ?? availableYears.First();
        model.SelectedYear = selectedYear;
        model.SoYeuCauDangXuLy = await _context.YeuCauSuaChua.CountAsync(r =>
            r.NgayGui.Year == selectedYear &&
            (r.TrangThai == "Đã tiếp nhận" ||
             r.TrangThai == "Chờ sửa chữa" ||
             r.TrangThai == "Đã sửa chữa"));

        model.CacNhom.Add(await TaoNhom("1. Số thiết bị theo loại thiết bị", "Số thiết bị",
            _context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi)
                .Select(x => new ThongKeMucViewModel { Nhan = x.TenLoaiThietBi, GiaTri = x.ThietBis.Count() })));
        // Requests per equipment filtered by selected year
        model.CacNhom.Add(await TaoNhom("2. Số yêu cầu sửa chữa theo thiết bị", "Số yêu cầu",
            _context.ThietBi.AsNoTracking().OrderBy(x => x.TenThietBi)
                .Select(x => new ThongKeMucViewModel { Nhan = x.TenThietBi + " (" + x.SoSeri + ")", GiaTri = x.YeuCauSuaChua.Count(y => y.NgayGui.Year == selectedYear) })));
        // Requests by status for selected year
        model.CacNhom.Add(await TaoNhom("3. Số yêu cầu theo trạng thái", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear).GroupBy(x => x.TrangThai).OrderBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        // Requests by priority for selected year
        model.CacNhom.Add(await TaoNhom("4. Số yêu cầu theo mức độ ưu tiên", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear).GroupBy(x => x.MucDoUuTien).OrderBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        // Most broken equipment within selected year
        model.CacNhom.Add(await TaoNhom("5. Thiết bị có yêu cầu hỏng nhiều nhất (tối đa 10)", "Số yêu cầu",
            _context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear)
                .GroupBy(y => new { y.MaThietBi, y.ThietBi.TenThietBi, y.ThietBi.SoSeri })
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key.TenThietBi + " (" + g.Key.SoSeri + ")", GiaTri = g.Count() })
                .OrderByDescending(x => x.GiaTri).ThenBy(x => x.Nhan).Take(10)));
        var equipmentTypes = await _context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi)
            .Select(x => new { x.MaLoaiThietBi, x.TenLoaiThietBi }).ToListAsync();
        var completedGroups = await (
            from request in _context.YeuCauSuaChua.AsNoTracking()
            join device in _context.ThietBi.AsNoTracking() on request.MaThietBi equals device.MaThietBi
            join type in _context.LoaiThietBi.AsNoTracking() on device.MaLoaiThietBi equals type.MaLoaiThietBi
            where request.TrangThai == "Hoàn thành" && request.NgayGui.Year == selectedYear
            group request.MaYeuCau by new { type.MaLoaiThietBi, type.TenLoaiThietBi } into g
            select new { g.Key.MaLoaiThietBi, Count = g.Count() }).ToListAsync();
        var completedLookup = completedGroups.ToDictionary(x => x.MaLoaiThietBi, x => x.Count);
        model.CacNhom.Add(TaoNhomTuDanhSach("6. Yêu cầu hoàn thành theo loại thiết bị", "Yêu cầu hoàn thành", "so",
            equipmentTypes.Select(x => new ThongKeMucViewModel
            {
                Nhan = x.TenLoaiThietBi,
                GiaTri = completedLookup.TryGetValue(x.MaLoaiThietBi, out var count) ? count : 0
            }).ToList()));

        // Requests by month - only for selected year
        var requestMonths = await _context.YeuCauSuaChua.AsNoTracking()
            .Where(y => y.NgayGui.Year == selectedYear)
            .GroupBy(y => new { y.NgayGui.Year, y.NgayGui.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Month).ToListAsync();
        // Ensure all 12 months are present
        var months = Enumerable.Range(1,12).Select(m => new ThongKeMucViewModel { Nhan = $"{m:D2}/{selectedYear}", GiaTri = 0M }).ToList();
        foreach(var m in requestMonths) { var item = months.FirstOrDefault(x => x.Nhan == $"{m.Month:D2}/{m.Year}"); if(item!=null) item.GiaTri = m.Count; }
        model.CacNhom.Add(TaoNhomTuDanhSach("7. Yêu cầu gửi theo tháng", "Số yêu cầu", "so", months));

        // Schedules by month - filter by selected year and exclude canceled
        var scheduleMonths = await _context.LichSuaChua.AsNoTracking()
            .Where(l => l.TrangThai != "Đã hủy" && l.ThoiGianBatDau.Year == selectedYear)
            .GroupBy(l => new { l.ThoiGianBatDau.Year, l.ThoiGianBatDau.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Month).ToListAsync();
        var schedMonths = Enumerable.Range(1,12).Select(m => new ThongKeMucViewModel { Nhan = $"{m:D2}/{selectedYear}", GiaTri = 0M }).ToList();
        foreach(var m in scheduleMonths) { var item = schedMonths.FirstOrDefault(x => x.Nhan == $"{m.Month:D2}/{m.Year}"); if(item!=null) item.GiaTri = m.Count; }
        model.CacNhom.Add(TaoNhomTuDanhSach("8. Lịch theo tháng hoạt động dự kiến (tháng bắt đầu; không gồm lịch hủy)", "Số lịch", "so", schedMonths));

        var costGroups = await (
            from result in _context.KetQuaSuaChua.AsNoTracking()
            join request in _context.YeuCauSuaChua.AsNoTracking() on result.MaYeuCau equals request.MaYeuCau
            join device in _context.ThietBi.AsNoTracking() on request.MaThietBi equals device.MaThietBi
            // Apply selectedYear filter: include results whose request NgayGui is in the selected reporting year
            where request.NgayGui.Year == model.SelectedYear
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

        // Average processing time by priority constrained to selected year (based on request.NgayGui)
        var averageDaysByPriority = await (
            from request in _context.YeuCauSuaChua.AsNoTracking()
            join result in _context.KetQuaSuaChua.AsNoTracking() on request.MaYeuCau equals result.MaYeuCau
            where result.NgayCapNhat >= request.NgayGui && request.NgayGui.Year == model.SelectedYear
            group EF.Functions.DateDiffMinute(request.NgayGui, result.NgayCapNhat) by request.MucDoUuTien into g
            orderby g.Key
            select new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Average(minutes => (decimal)minutes) / 1440m })
            .ToListAsync();
        model.CacNhom.Add(TaoNhomTuDanhSach("10. Thời gian xử lý trung bình theo mức ưu tiên", "Thời gian trung bình", "ngay", averageDaysByPriority));

        // Success rate among requests with results within selected year (request.NgayGui)
        var requestsWithResult = await _context.YeuCauSuaChua
            .CountAsync(y => y.NgayGui.Year == model.SelectedYear && _context.KetQuaSuaChua.Any(k => k.MaYeuCau == y.MaYeuCau));
        var successfulResults = await (
            from r in _context.KetQuaSuaChua.AsNoTracking()
            join req in _context.YeuCauSuaChua.AsNoTracking() on r.MaYeuCau equals req.MaYeuCau
            where req.NgayGui.Year == model.SelectedYear && r.KetQua == "Hoàn thành"
            select r).CountAsync();
        var successRate = requestsWithResult == 0 ? 0m : (decimal)successfulResults / requestsWithResult;
        model.CacNhom.Add(TaoNhomTuDanhSach("11. Tỷ lệ thành công trong các yêu cầu có kết quả", "Tỷ lệ", "phantram",
            new List<ThongKeMucViewModel>
            {
                new() { Nhan = $"Hoàn thành / có kết quả ({successfulResults}/{requestsWithResult})", GiaTri = successRate }
            }));

        // Technician workload: use schedules within selected year
        model.CacNhom.Add(await TaoNhom("12. Số công việc theo kỹ thuật viên (không gồm lịch hủy)", "Số công việc",
            _context.LichSuaChua.AsNoTracking().Where(l => l.TrangThai != "Đã hủy" && l.ThoiGianBatDau.Year == model.SelectedYear)
                .GroupBy(l => l.KyThuatVien!.HoTen).OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
                .Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        return View(model);
    }

    private static async Task<ThongKeNhomViewModel> TaoNhom(string title, string valueLabel, IQueryable<ThongKeMucViewModel> query) =>
        new() { TieuDe = title, TenCotGiaTri = valueLabel, DuLieu = await query.ToListAsync() };

    private static ThongKeNhomViewModel TaoNhomTuDanhSach(string title, string valueLabel, string valueKind, List<ThongKeMucViewModel> data) =>
        new() { TieuDe = title, TenCotGiaTri = valueLabel, KieuGiaTri = valueKind, DuLieu = data };
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int? year, int? month, string? query)
    {
        var vaiTro = HttpContext.Session.GetString("VaiTro");
        if (vaiTro is not ("Admin" or "Điều phối kỹ thuật")) return Forbid();

        var now = DateTime.Now;
        if ((year.HasValue && (year.Value < 1900 || year.Value > now.Year + 5)) ||
            (month.HasValue && (month.Value < 1 || month.Value > 12)))
            return BadRequest("Kỳ báo cáo không hợp lệ.");

        var selectedYear = year ?? now.Year;
        var selectedMonth = month ?? now.Month;
        var dauThang = new DateTime(now.Year, now.Month, 1);
        var dauThangSau = dauThang.AddMonths(1);
        var model = new DashboardViewModel
        {
            TongLoaiThietBi = await _context.LoaiThietBi.CountAsync(),
            TongThietBi = await _context.ThietBi.CountAsync(),
            ThietBiDangSuDung = await _context.ThietBi.CountAsync(t => t.TrangThai == "Đang sử dụng"),
            TongNguoiYeuCau = await _context.NguoiYeuCau.CountAsync(),
            TongYeuCau = await _context.YeuCauSuaChua.CountAsync(),
            YeuCauChoTiepNhan = await _context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Chờ tiếp nhận"),
            YeuCauDaTiepNhan = await _context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Đã tiếp nhận"),
            LichSapToi = await _context.LichSuaChua.CountAsync(l => l.TrangThai == "Đã lên lịch" && l.ThoiGianBatDau >= now && l.ThoiGianKetThuc > now),
            YeuCauHoanThanh = await _context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Hoàn thành"),
            ChiPhiThangNay = await _context.KetQuaSuaChua
                .Where(k => k.NgayCapNhat >= dauThang && k.NgayCapNhat < dauThangSau)
                .SumAsync(k => (decimal?)(k.ChiPhiLinhKien + k.ChiPhiNhanCong)) ?? 0m
        };

        var requestYears = await _context.YeuCauSuaChua.AsNoTracking()
            .Where(y => y.NgayGui.Year >= 1900 && y.NgayGui.Year <= now.Year + 5)
            .Select(y => y.NgayGui.Year).Distinct().ToListAsync();
        model.SelectedYear = selectedYear;
        model.SelectedMonth = selectedMonth;
        model.AvailableYears = requestYears.Append(now.Year).Append(selectedYear)
            .Distinct().OrderByDescending(value => value).ToList();

        var selectedYearStart = new DateTime(selectedYear, 1, 1);
        var selectedYearEnd = selectedYearStart.AddYears(1);
        model.RequestStatuses = await _context.YeuCauSuaChua.AsNoTracking()
            .Where(y => y.NgayGui >= selectedYearStart && y.NgayGui < selectedYearEnd)
            .GroupBy(y => y.TrangThai)
            .OrderBy(group => group.Key)
            .Select(group => new DashboardRequestStatusViewModel
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        var selectedPeriodStart = new DateTime(selectedYear, selectedMonth, 1);
        var selectedPeriodEnd = selectedPeriodStart.AddMonths(1);
        var systemStatuses = await _context.YeuCauSuaChua.AsNoTracking()
            .Select(y => y.TrangThai).Distinct().OrderBy(status => status).ToListAsync();
        var countsByStatus = await _context.YeuCauSuaChua.AsNoTracking()
            .Where(y => y.NgayGui >= selectedPeriodStart && y.NgayGui < selectedPeriodEnd)
            .GroupBy(y => y.TrangThai)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Status, item => item.Count);

        model.MonthlyRequestStatuses = systemStatuses.Select(status => new DashboardRequestStatusViewModel
        {
            Status = status,
            Count = countsByStatus.GetValueOrDefault(status)
        }).ToList();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var normalizedQuery = query.Trim();
            if (normalizedQuery.Length > 100)
                normalizedQuery = normalizedQuery[..100];
            model.SearchQuery = normalizedQuery;

            var matchingDevices = await _context.ThietBi.AsNoTracking()
                .Where(device => device.TenThietBi.Contains(normalizedQuery) ||
                    device.SoSeri.Contains(normalizedQuery) ||
                    device.LoaiThietBi.TenLoaiThietBi.Contains(normalizedQuery))
                .OrderBy(device => device.TenThietBi)
                .Take(10)
                .Select(device => new
                {
                    device.MaThietBi,
                    device.TenThietBi,
                    device.SoSeri,
                    Category = device.LoaiThietBi.TenLoaiThietBi
                })
                .ToListAsync();

            model.SearchResults = matchingDevices.Select(device => new DashboardSearchResultViewModel
            {
                Type = "Thiết bị",
                Title = device.TenThietBi,
                Description = $"Số seri: {device.SoSeri} · Loại: {device.Category}",
                Url = Url.Action("Details", "ThietBi", new { mathietbi = device.MaThietBi })!,
                Icon = "bi-pc-display"
            }).ToList();

            if (vaiTro == "Admin")
            {
                var matchingCategories = await _context.LoaiThietBi.AsNoTracking()
                    .Where(category => category.TenLoaiThietBi.Contains(normalizedQuery))
                    .OrderBy(category => category.TenLoaiThietBi)
                    .Take(10)
                    .Select(category => new
                    {
                        category.MaLoaiThietBi,
                        category.TenLoaiThietBi,
                        category.TrangThai
                    })
                    .ToListAsync();

                model.SearchResults.AddRange(matchingCategories.Select(category => new DashboardSearchResultViewModel
                {
                    Type = "Loại thiết bị",
                    Title = category.TenLoaiThietBi,
                    Description = $"Trạng thái: {category.TrangThai}",
                    Url = Url.Action("Details", "LoaiThietBi", new { maloaithietbi = category.MaLoaiThietBi })!,
                    Icon = "bi-boxes"
                }));
            }
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> SearchSuggestions(string? term)
    {
        var vaiTro = HttpContext.Session.GetString("VaiTro");
        if (vaiTro is not ("Admin" or "Điều phối kỹ thuật"))
            return Forbid();

        if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            return Json(Array.Empty<DashboardSearchResultViewModel>());

        var normalizedTerm = term.Trim();
        if (normalizedTerm.Length > 100)
            normalizedTerm = normalizedTerm[..100];

        var devices = await _context.ThietBi.AsNoTracking()
            .Where(device => device.TenThietBi.Contains(normalizedTerm) ||
                device.SoSeri.Contains(normalizedTerm) ||
                device.LoaiThietBi.TenLoaiThietBi.Contains(normalizedTerm))
            .OrderBy(device => device.TenThietBi)
            .Take(8)
            .Select(device => new
            {
                device.MaThietBi,
                device.TenThietBi,
                device.SoSeri,
                Category = device.LoaiThietBi.TenLoaiThietBi
            })
            .ToListAsync();

        var suggestions = devices.Select(device => new DashboardSearchResultViewModel
        {
            Type = "Thiết bị",
            Title = device.TenThietBi,
            Description = $"Số seri: {device.SoSeri} · Loại: {device.Category}",
            Url = Url.Action("Details", "ThietBi", new { mathietbi = device.MaThietBi })!,
            Icon = "bi-pc-display"
        }).ToList();

        if (vaiTro == "Admin")
        {
            var categories = await _context.LoaiThietBi.AsNoTracking()
                .Where(category => category.TenLoaiThietBi.Contains(normalizedTerm))
                .OrderBy(category => category.TenLoaiThietBi)
                .Take(8)
                .Select(category => new
                {
                    category.MaLoaiThietBi,
                    category.TenLoaiThietBi,
                    category.TrangThai
                })
                .ToListAsync();

            suggestions.AddRange(categories.Select(category => new DashboardSearchResultViewModel
            {
                Type = "Loại thiết bị",
                Title = category.TenLoaiThietBi,
                Description = $"Trạng thái: {category.TrangThai}",
                Url = Url.Action("Details", "LoaiThietBi", new { maloaithietbi = category.MaLoaiThietBi })!,
                Icon = "bi-boxes"
            }));
        }

        return Json(suggestions);
    }
}

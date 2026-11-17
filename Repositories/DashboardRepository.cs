using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class DashboardRepository(AppDbContext context) : IDashboardRepository
{
    public async Task<DashboardViewModel> GetDashboardAsync(int selectedYear, int selectedMonth, string? query, string role, int? accountId)
    {
        if (role == "Kỹ thuật viên")
            return await GetTechnicianDashboardAsync(selectedYear, selectedMonth, accountId);

        var now = DateTime.Now;
        var start = new DateTime(now.Year, now.Month, 1);
        var end = start.AddMonths(1);
        var model = new DashboardViewModel
        {
            TongLoaiThietBi = await context.LoaiThietBi.CountAsync(),
            TongThietBi = await context.ThietBi.CountAsync(),
            ThietBiDangSuDung = await context.ThietBi.CountAsync(t => t.TrangThai == "Đang sử dụng"),
            TongNguoiYeuCau = await context.NguoiYeuCau.CountAsync(),
            TongYeuCau = await context.YeuCauSuaChua.CountAsync(),
            YeuCauChoTiepNhan = await context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Chờ tiếp nhận"),
            YeuCauDaTiepNhan = await context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Đã tiếp nhận"),
            LichSapToi = await context.LichSuaChua.CountAsync(l => l.TrangThai == "Đã lên lịch" && l.ThoiGianBatDau >= now && l.ThoiGianKetThuc > now),
            YeuCauHoanThanh = await context.YeuCauSuaChua.CountAsync(y => y.TrangThai == "Hoàn thành"),
            ChiPhiThangNay = await context.KetQuaSuaChua.Where(k => k.NgayCapNhat >= start && k.NgayCapNhat < end).SumAsync(k => (decimal?)(k.ChiPhiLinhKien + k.ChiPhiNhanCong)) ?? 0m,
            SelectedYear = selectedYear,
            SelectedMonth = selectedMonth
        };
        var years = await context.YeuCauSuaChua.AsNoTracking().Where(y => y.NgayGui.Year >= 1900 && y.NgayGui.Year <= now.Year + 5).Select(y => y.NgayGui.Year).Distinct().ToListAsync();
        model.AvailableYears = years.Append(now.Year).Append(selectedYear).Distinct().OrderByDescending(y => y).ToList();
        model.AvailableRequestStatuses = await context.YeuCauSuaChua.AsNoTracking().Select(y => y.TrangThai).Distinct().OrderBy(s => s).ToListAsync();
        var periods = await context.YeuCauSuaChua.AsNoTracking().GroupBy(y => new { y.NgayGui.Year, y.NgayGui.Month, y.TrangThai }).Select(g => new DashboardRequestStatusPeriodViewModel { Year = g.Key.Year, Month = g.Key.Month, Status = g.Key.TrangThai, Count = g.Count() }).ToListAsync();
        model.RequestStatusPeriods = periods;
        model.RequestStatuses = periods.Where(x => x.Year == selectedYear).GroupBy(x => x.Status).Select(g => new DashboardRequestStatusViewModel { Status = g.Key, Count = g.Sum(x => x.Count) }).ToList();
        foreach (var status in model.AvailableRequestStatuses.Where(s => model.RequestStatuses.All(x => x.Status != s))) model.RequestStatuses.Add(new DashboardRequestStatusViewModel { Status = status, Count = 0 });
        if (!string.IsNullOrWhiteSpace(query)) model.SearchResults = await SearchAsync(query.Trim()[..Math.Min(query.Trim().Length, 100)], role);
        return model;
    }

    private async Task<DashboardViewModel> GetTechnicianDashboardAsync(int selectedYear, int selectedMonth, int? accountId)
    {
        var model = new DashboardViewModel
        {
            SelectedYear = selectedYear,
            SelectedMonth = selectedMonth
        };

        if (!accountId.HasValue) return model;

        var technicianId = await context.KyThuatVien.AsNoTracking()
            .Where(k => k.MaTaiKhoan == accountId.Value)
            .Select(k => (int?)k.MaKyThuatVien)
            .FirstOrDefaultAsync();
        if (!technicianId.HasValue) return model;

        var now = DateTime.Now;
        var assignedSchedules = context.LichSuaChua.AsNoTracking()
            .Where(l => l.MaKyThuatVien == technicianId.Value);
        var assignedRequests = context.YeuCauSuaChua.AsNoTracking()
            .Where(y => y.LichSuaChuas.Any(l => l.MaKyThuatVien == technicianId.Value));
        var assignedResults = context.KetQuaSuaChua.AsNoTracking()
            .Where(k => k.YeuCauSuaChua != null && k.YeuCauSuaChua.LichSuaChuas.Any(l => l.MaKyThuatVien == technicianId.Value));

        model.KtvTongLich = await assignedSchedules.CountAsync();
        model.KtvLichChoThucHien = await assignedSchedules.CountAsync(l => l.TrangThai == "Đã lên lịch");
        model.KtvKetQuaChoXacNhan = await assignedResults.CountAsync(k =>
            k.KetQua == "Không sửa được" &&
            k.YeuCauSuaChua != null &&
            k.YeuCauSuaChua.TrangThai == "Đã sửa chữa");
        model.KtvLichDaHoanThanh = await assignedSchedules.CountAsync(l => l.TrangThai == "Đã hoàn thành");

        model.KtvLichSapToi = await assignedSchedules
            .Where(l => l.TrangThai == "Đã lên lịch" && l.ThoiGianBatDau >= now)
            .OrderBy(l => l.ThoiGianBatDau)
            .Take(6)
            .Select(l => new DashboardTechnicianScheduleViewModel
            {
                MaLich = l.MaLich,
                MaYeuCau = l.MaYeuCau,
                TenThietBi = l.YeuCauSuaChua == null || l.YeuCauSuaChua.ThietBi == null
                    ? "Không xác định"
                    : l.YeuCauSuaChua.ThietBi.TenThietBi,
                ThoiGianBatDau = l.ThoiGianBatDau,
                ThoiGianKetThuc = l.ThoiGianKetThuc,
                TrangThai = l.TrangThai,
                DiaDiem = l.DiaDiem
            })
            .ToListAsync();

        var recentSchedules = await assignedSchedules
            .OrderByDescending(l => l.ThoiGianBatDau)
            .Take(5)
            .Select(l => new DashboardTechnicianActivityViewModel
            {
                TieuDe = $"Lịch sửa chữa #{l.MaLich}",
                MoTa = (l.YeuCauSuaChua == null || l.YeuCauSuaChua.ThietBi == null
                    ? "Thiết bị không xác định"
                    : l.YeuCauSuaChua.ThietBi.TenThietBi) + $" · {l.TrangThai}",
                ThoiGian = l.ThoiGianBatDau,
                Icon = "bi-calendar-event",
                MaLich = l.MaLich,
                MaYeuCau = l.MaYeuCau
            })
            .ToListAsync();
        var recentResults = await assignedResults
            .OrderByDescending(k => k.NgayCapNhat)
            .Take(5)
            .Select(k => new DashboardTechnicianActivityViewModel
            {
                TieuDe = $"Kết quả yêu cầu #{k.MaYeuCau}",
                MoTa = k.KetQua,
                ThoiGian = k.NgayCapNhat,
                Icon = "bi-clipboard-check",
                MaKetQua = k.MaKetQua,
                MaYeuCau = k.MaYeuCau
            })
            .ToListAsync();
        model.KtvHoatDongGanDay = recentSchedules
            .Concat(recentResults)
            .OrderByDescending(x => x.ThoiGian)
            .Take(6)
            .ToList();

        var years = await assignedRequests
            .Where(y => y.NgayGui.Year >= 1900 && y.NgayGui.Year <= now.Year + 5)
            .Select(y => y.NgayGui.Year)
            .Distinct()
            .ToListAsync();
        model.AvailableYears = years.Append(now.Year).Append(selectedYear).Distinct().OrderByDescending(y => y).ToList();
        model.AvailableRequestStatuses = await assignedRequests
            .Select(y => y.TrangThai)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();
        var periods = await assignedRequests
            .GroupBy(y => new { y.NgayGui.Year, y.NgayGui.Month, y.TrangThai })
            .Select(g => new DashboardRequestStatusPeriodViewModel
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Status = g.Key.TrangThai,
                Count = g.Count()
            })
            .ToListAsync();
        model.RequestStatusPeriods = periods;
        model.RequestStatuses = periods
            .Where(x => x.Year == selectedYear)
            .GroupBy(x => x.Status)
            .Select(g => new DashboardRequestStatusViewModel { Status = g.Key, Count = g.Sum(x => x.Count) })
            .ToList();
        foreach (var status in model.AvailableRequestStatuses.Where(s => model.RequestStatuses.All(x => x.Status != s)))
            model.RequestStatuses.Add(new DashboardRequestStatusViewModel { Status = status, Count = 0 });

        return model;
    }

    public async Task<List<DashboardSearchResultViewModel>> SearchAsync(string term, string role)
    {
        var devices = await context.ThietBi.AsNoTracking().Where(d => d.TenThietBi.Contains(term) || d.SoSeri.Contains(term) || d.LoaiThietBi.TenLoaiThietBi.Contains(term)).OrderBy(d => d.TenThietBi).Take(10).Select(d => new { d.MaThietBi, d.TenThietBi, d.SoSeri, Category = d.LoaiThietBi.TenLoaiThietBi }).ToListAsync();
        var result = devices.Select(d => new DashboardSearchResultViewModel { Type = "Thiết bị", Title = d.TenThietBi, Description = $"Số seri: {d.SoSeri} · Loại: {d.Category}", Url = $"/ThietBi/Details?mathietbi={d.MaThietBi}", Icon = "bi-pc-display" }).ToList();
        if (role == "Admin")
        {
            var categories = await context.LoaiThietBi.AsNoTracking().Where(c => c.TenLoaiThietBi.Contains(term)).OrderBy(c => c.TenLoaiThietBi).Take(10).Select(c => new { c.MaLoaiThietBi, c.TenLoaiThietBi, c.TrangThai }).ToListAsync();
            result.AddRange(categories.Select(c => new DashboardSearchResultViewModel { Type = "Loại thiết bị", Title = c.TenLoaiThietBi, Description = $"Trạng thái: {c.TrangThai}", Url = $"/LoaiThietBi/Details?maloaithietbi={c.MaLoaiThietBi}", Icon = "bi-boxes" }));
        }
        return result;
    }
}

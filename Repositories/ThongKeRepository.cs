using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;

public sealed class ThongKeRepository(AppDbContext context) : IThongKeRepository
{
    public async Task<List<int>> GetAvailableYearsAsync()
    {
        var years = await context.YeuCauSuaChua.Select(y => y.NgayGui.Year)
            .Union(context.LichSuaChua.Select(l => l.ThoiGianBatDau.Year))
            .Union(context.KetQuaSuaChua.Select(k => k.NgayCapNhat.Year))
            .Distinct().OrderByDescending(y => y).ToListAsync();
        return years.Count == 0 ? [DateTime.Now.Year] : years;
    }
    public async Task<ThongKeViewModel> GetStatisticsAsync(int selectedYear)
    {
        var model = new ThongKeViewModel { SelectedYear = selectedYear };
        model.SoYeuCauDangXuLy = await context.YeuCauSuaChua.CountAsync(r => r.NgayGui.Year == selectedYear && (r.TrangThai == "Đã tiếp nhận" || r.TrangThai == "Chờ sửa chữa" || r.TrangThai == "Đã sửa chữa"));
        model.CacNhom.Add(await GroupAsync("1. Số thiết bị theo loại thiết bị", "Số thiết bị", context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi).Select(x => new ThongKeMucViewModel { Nhan = x.TenLoaiThietBi, GiaTri = x.ThietBis.Count() })));
        model.CacNhom.Add(await GroupAsync("2. Số yêu cầu sửa chữa theo thiết bị", "Số yêu cầu", context.ThietBi.AsNoTracking().OrderBy(x => x.TenThietBi).Select(x => new ThongKeMucViewModel { Nhan = x.TenThietBi + " (" + x.SoSeri + ")", GiaTri = x.YeuCauSuaChua.Count(y => y.NgayGui.Year == selectedYear) })));
        model.CacNhom.Add(await GroupAsync("3. Số yêu cầu theo trạng thái", "Số yêu cầu", context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear).GroupBy(x => x.TrangThai).OrderBy(g => g.Key).Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        model.CacNhom.Add(await GroupAsync("4. Số yêu cầu theo mức độ ưu tiên", "Số yêu cầu", context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear).GroupBy(x => x.MucDoUuTien).OrderBy(g => g.Key).Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        model.CacNhom.Add(await GroupAsync("5. Thiết bị có yêu cầu hỏng nhiều nhất (tối đa 10)", "Số yêu cầu", context.YeuCauSuaChua.AsNoTracking().Where(r => r.NgayGui.Year == selectedYear).GroupBy(y => new { y.MaThietBi, y.ThietBi.TenThietBi, y.ThietBi.SoSeri }).Select(g => new ThongKeMucViewModel { Nhan = g.Key.TenThietBi + " (" + g.Key.SoSeri + ")", GiaTri = g.Count() }).OrderByDescending(x => x.GiaTri).ThenBy(x => x.Nhan).Take(10)));
        var types = await context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi).Select(x => new { x.MaLoaiThietBi, x.TenLoaiThietBi }).ToListAsync();
        var completed = await (from r in context.YeuCauSuaChua.AsNoTracking() join d in context.ThietBi.AsNoTracking() on r.MaThietBi equals d.MaThietBi join t in context.LoaiThietBi.AsNoTracking() on d.MaLoaiThietBi equals t.MaLoaiThietBi where r.TrangThai == "Hoàn thành" && r.NgayGui.Year == selectedYear group r.MaYeuCau by new { t.MaLoaiThietBi } into g select new { g.Key.MaLoaiThietBi, Count = g.Count() }).ToListAsync();
        var lookup = completed.ToDictionary(x => x.MaLoaiThietBi, x => x.Count);
        model.CacNhom.Add(new ThongKeNhomViewModel { TieuDe = "6. Yêu cầu hoàn thành theo loại thiết bị", TenCotGiaTri = "Yêu cầu hoàn thành", KieuGiaTri = "so", DuLieu = types.Select(x => new ThongKeMucViewModel { Nhan = x.TenLoaiThietBi, GiaTri = lookup.TryGetValue(x.MaLoaiThietBi, out var c) ? c : 0 }).ToList() });
        model.CacNhom.Add(await MonthlyAsync("7. Yêu cầu gửi theo tháng", "Số yêu cầu", context.YeuCauSuaChua.AsNoTracking().Where(y => y.NgayGui.Year == selectedYear).GroupBy(y => new { y.NgayGui.Year, y.NgayGui.Month }).Select(g => new MonthlyCount(g.Key.Year, g.Key.Month, g.Count()))));
        model.CacNhom.Add(await MonthlyAsync("8. Lịch theo tháng hoạt động dự kiến (tháng bắt đầu; không gồm lịch hủy)", "Số lịch", context.LichSuaChua.AsNoTracking().Where(l => l.TrangThai != "Đã hủy" && l.ThoiGianBatDau.Year == selectedYear).GroupBy(l => new { l.ThoiGianBatDau.Year, l.ThoiGianBatDau.Month }).Select(g => new MonthlyCount(g.Key.Year, g.Key.Month, g.Count()))));
        var costs = await (from r in context.KetQuaSuaChua.AsNoTracking() join q in context.YeuCauSuaChua.AsNoTracking() on r.MaYeuCau equals q.MaYeuCau join d in context.ThietBi.AsNoTracking() on q.MaThietBi equals d.MaThietBi where q.NgayGui.Year == selectedYear group new { d.MaLoaiThietBi, r.ChiPhiLinhKien, r.ChiPhiNhanCong } by d.MaLoaiThietBi into g select new { MaLoaiThietBi = g.Key, Total = g.Sum(x => x.ChiPhiLinhKien + x.ChiPhiNhanCong) }).ToListAsync();
        var costLookup = costs.ToDictionary(x => x.MaLoaiThietBi, x => x.Total);
        model.CacNhom.Add(new ThongKeNhomViewModel { TieuDe = "9. Chi phí sửa chữa theo loại thiết bị", TenCotGiaTri = "Tổng chi phí", KieuGiaTri = "tien", DuLieu = types.Select(x => new ThongKeMucViewModel { Nhan = x.TenLoaiThietBi, GiaTri = costLookup.TryGetValue(x.MaLoaiThietBi, out var c) ? c : 0 }).ToList() });
        model.CacNhom.Add(await GroupAsync("10. Thời gian xử lý trung bình theo mức ưu tiên", "Thời gian trung bình", context.YeuCauSuaChua.AsNoTracking().Join(context.KetQuaSuaChua.AsNoTracking(), q => q.MaYeuCau, r => r.MaYeuCau, (q, r) => new { q, r }).Where(x => x.r.NgayCapNhat >= x.q.NgayGui && x.q.NgayGui.Year == selectedYear).GroupBy(x => x.q.MucDoUuTien).OrderBy(g => g.Key).Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Average(x => (decimal)EF.Functions.DateDiffMinute(x.q.NgayGui, x.r.NgayCapNhat)) / 1440m })));
        var total = await context.YeuCauSuaChua.CountAsync(y => y.NgayGui.Year == selectedYear && context.KetQuaSuaChua.Any(k => k.MaYeuCau == y.MaYeuCau));
        var success = await context.KetQuaSuaChua.CountAsync(r => r.KetQua == "Hoàn thành" && context.YeuCauSuaChua.Any(q => q.MaYeuCau == r.MaYeuCau && q.NgayGui.Year == selectedYear));
        model.CacNhom.Add(new ThongKeNhomViewModel { TieuDe = "11. Tỷ lệ thành công trong các yêu cầu có kết quả", TenCotGiaTri = "Tỷ lệ", KieuGiaTri = "phantram", DuLieu = [new() { Nhan = $"Hoàn thành / có kết quả ({success}/{total})", GiaTri = total == 0 ? 0 : (decimal)success / total }] });
        model.CacNhom.Add(await GroupAsync("12. Số công việc theo kỹ thuật viên (không gồm lịch hủy)", "Số công việc", context.LichSuaChua.AsNoTracking().Where(l => l.TrangThai != "Đã hủy" && l.ThoiGianBatDau.Year == selectedYear).GroupBy(l => l.KyThuatVien!.HoTen).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Select(g => new ThongKeMucViewModel { Nhan = g.Key, GiaTri = g.Count() })));
        return model;
    }

    private static async Task<ThongKeNhomViewModel> GroupAsync(string title, string label, IQueryable<ThongKeMucViewModel> query) => new() { TieuDe = title, TenCotGiaTri = label, DuLieu = await query.ToListAsync() };
    private static async Task<ThongKeNhomViewModel> MonthlyAsync(string title, string label, IQueryable<MonthlyCount> query)
    {
        var rows = await query.ToListAsync();
        var year = rows.FirstOrDefault()?.Year ?? DateTime.Now.Year;
        return new ThongKeNhomViewModel
        {
            TieuDe = title,
            TenCotGiaTri = label,
            KieuGiaTri = "so",
            DuLieu = Enumerable.Range(1, 12).Select(month => new ThongKeMucViewModel
            {
                Nhan = $"{month:D2}/{year}",
                GiaTri = rows.FirstOrDefault(x => x.Month == month)?.Count ?? 0
            }).ToList()
        };
    }

    private sealed record MonthlyCount(int Year, int Month, int Count);
}

using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class DashboardController(IDashboardService service) : Controller
{
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Index(int? year, int? month, string? query)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật" or "Kỹ thuật viên")) return StatusCode(403);
        var accountId = HttpContext.Session.GetInt32("MaTaiKhoan");
        if (accountId is null) return StatusCode(403);
        var now = DateTime.Now;
        if (!service.IsValidPeriod(year, month, now)) return BadRequest("Kỳ báo cáo không hợp lệ.");
        var model = await service.GetDashboardAsync(year ?? now.Year, month ?? now.Month, query, role, accountId, HttpContext.Session.GetString("HoTen") ?? string.Empty);
        return View(model);
    }

    [HttpGet]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> SearchSuggestions(string? term)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return StatusCode(403);
        if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            return Json(Array.Empty<DashboardSearchResultViewModel>());
        var normalized = term.Trim();
        if (normalized.Length > 100) normalized = normalized[..100];
        return Json(await service.SearchAsync(normalized, role));
    }
}

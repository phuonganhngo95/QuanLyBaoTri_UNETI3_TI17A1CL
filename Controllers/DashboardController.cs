using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class DashboardController(IDashboardService service) : Controller
{
    public async Task<IActionResult> Index(int? year, int? month, string? query)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return Forbid();
        var now = DateTime.Now;
        if (!service.IsValidPeriod(year, month, now)) return BadRequest("Kỳ báo cáo không hợp lệ.");
        var model = await service.GetDashboardAsync(year ?? now.Year, month ?? now.Month, query, role);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> SearchSuggestions(string? term)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return Forbid();
        if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            return Json(Array.Empty<DashboardSearchResultViewModel>());
        var normalized = term.Trim();
        if (normalized.Length > 100) normalized = normalized[..100];
        return Json(await service.SearchAsync(normalized, role));
    }
}
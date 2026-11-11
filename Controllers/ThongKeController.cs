using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public class ThongKeController(IThongKeService service) : Controller
{
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Index(int? year)
    {
        var role = HttpContext.Session.GetString("VaiTro");
        if (role is not ("Admin" or "Điều phối kỹ thuật")) return StatusCode(403);

        var availableYears = await service.GetAvailableYearsAsync();
        var selectedYear = year ?? availableYears.First();
        if (selectedYear < 1900 || selectedYear > DateTime.Now.Year + 5)
            return BadRequest("Năm báo cáo không hợp lệ.");

        var model = await service.GetStatisticsAsync(selectedYear);
        model.AvailableYears = availableYears;
        return View(model);
    }
}

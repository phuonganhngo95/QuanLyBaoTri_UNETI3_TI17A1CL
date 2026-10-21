using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class KetQuaSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public KetQuaSuaChuaController(AppDbContext context) => _context = context;

    private string? VaiTro => HttpContext.Session.GetString("VaiTro");
    private bool CoQuyenQuanLy => VaiTro is "Admin" or "Điều phối kỹ thuật";

    private async Task NapLuaChon(int? maYeuCau = null, int? maLich = null)
    {
        var requests = await _context.YeuCauSuaChua
            .Where(y => (y.TrangThai == "Đã sửa chữa" && y.KetQuaSuaChua == null &&
                         y.LichSuaChuas.Any(l => l.TrangThai == "Đã hoàn thành")) || y.MaYeuCau == maYeuCau)
            .OrderBy(y => y.MaYeuCau)
            .Select(y => new { y.MaYeuCau, Text = $"#{y.MaYeuCau} - {y.ThietBi.TenThietBi}" })
            .ToListAsync();
        var scheduleRows = await _context.LichSuaChua
            .Where(l => (l.TrangThai == "Đã hoàn thành" && l.YeuCauSuaChua!.TrangThai == "Đã sửa chữa") || l.MaLich == maLich)
            .OrderByDescending(l => l.ThoiGianKetThuc)
            .Select(l => new { l.MaLich, l.MaYeuCau, l.ThoiGianBatDau })
            .ToListAsync();
        var schedules = scheduleRows.Select(l => new
        {
            l.MaLich,
            Text = $"Lịch #{l.MaLich} - yêu cầu #{l.MaYeuCau} ({l.ThoiGianBatDau:dd/MM/yyyy HH:mm})"
        }).ToList();
        ViewBag.MaYeuCau = new SelectList(requests, "MaYeuCau", "Text", maYeuCau);
        ViewBag.MaLich = new SelectList(schedules, "MaLich", "Text", maLich);
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.CoQuyenQuanLy = CoQuyenQuanLy;
        ViewBag.LaDieuPhoi = VaiTro == "Điều phối kỹ thuật";
        var query = _context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).AsNoTracking();
        if (!CoQuyenQuanLy)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            query = query.Where(k => k.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == maTaiKhoan);
        }
        return View(await query.OrderByDescending(k => k.NgayCapNhat).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var result = await _context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(k => k.MaKetQua == id);
        if (result == null) return NotFound();
        if (!CoQuyenQuanLy && result.YeuCauSuaChua?.NguoiYeuCau.MaTaiKhoan != HttpContext.Session.GetInt32("MaTaiKhoan")) return Forbid();
        ViewBag.ChoXacNhan = result.KetQua == "Không sửa được" && result.YeuCauSuaChua?.TrangThai == "Đã sửa chữa";
        return View(result);
    }

    public async Task<IActionResult> Create()
    {
        if (!CoQuyenQuanLy) return Forbid();
        await NapLuaChon();
        return View(new KetQuaSuaChuaCreateViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KetQuaSuaChuaCreateViewModel input)
    {
        if (!CoQuyenQuanLy) return Forbid();
        var request = await _context.YeuCauSuaChua.Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y => y.MaYeuCau == input.MaYeuCau);
        var schedule = await _context.LichSuaChua.FirstOrDefaultAsync(l => l.MaLich == input.MaLich);
        if (request == null || request.TrangThai != "Đã sửa chữa")
            ModelState.AddModelError(nameof(input.MaYeuCau), "Chỉ yêu cầu ở trạng thái 'Đã sửa chữa' mới nhận kết quả cuối cùng.");
        if (schedule == null || schedule.TrangThai == "Đã hủy" || schedule.MaYeuCau != input.MaYeuCau || schedule.TrangThai != "Đã hoàn thành")
            ModelState.AddModelError(nameof(input.MaLich), "Lịch phải tồn tại, đã hoàn thành, chưa bị hủy và thuộc yêu cầu đã chọn.");
        if (await _context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == input.MaYeuCau))
            ModelState.AddModelError(nameof(input.MaYeuCau), "Yêu cầu này đã có kết quả sửa chữa.");
        if (!ModelState.IsValid || request == null || schedule == null)
        {
            await NapLuaChon(input.MaYeuCau, input.MaLich);
            return View(input);
        }

        var result = new KetQuaSuaChua
        {
            MaYeuCau = input.MaYeuCau,
            NguyenNhan = input.NguyenNhan.Trim(),
            CachKhacPhuc = input.CachKhacPhuc.Trim(),
            ChiPhiLinhKien = input.ChiPhiLinhKien,
            ChiPhiNhanCong = input.ChiPhiNhanCong,
            KetQua = input.KetQua,
            NgayCapNhat = DateTime.Now
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.KetQuaSuaChua.Add(result);
        if (result.KetQua == "Hoàn thành")
        {
            request.TrangThai = "Hoàn thành";
            var otherRequests = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == request.MaThietBi && y.MaYeuCau != request.MaYeuCau &&
                (y.TrangThai == "Chờ tiếp nhận" || y.TrangThai == "Đã tiếp nhận" || y.TrangThai == "Chờ sửa chữa" || y.TrangThai == "Đã sửa chữa"));
            var otherSchedules = await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau != request.MaYeuCau && l.YeuCauSuaChua!.MaThietBi == request.MaThietBi && l.TrangThai == "Đã lên lịch");
            if (!otherRequests && !otherSchedules) request.ThietBi.TrangThai = "Đang sử dụng";
        }
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = result.KetQua == "Không sửa được"
            ? "Đã ghi nhận kết quả. Thiết bị chỉ được ngừng sử dụng sau khi Điều phối kỹ thuật xác nhận."
            : "Đã ghi nhận kết quả sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhanKhongSuaDuoc(int id)
    {
        if (VaiTro != "Điều phối kỹ thuật") return Forbid();
        var result = await _context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(k => k.MaKetQua == id);
        if (result == null) return NotFound();
        var request = result.YeuCauSuaChua;
        if (result.KetQua != "Không sửa được" || request == null || request.TrangThai != "Đã sửa chữa")
            return BadRequest("Kết quả không ở trạng thái chờ xác nhận.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        request.TrangThai = "Không sửa được";
        var otherRequests = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == request.MaThietBi && y.MaYeuCau != request.MaYeuCau &&
            (y.TrangThai == "Chờ tiếp nhận" || y.TrangThai == "Đã tiếp nhận" || y.TrangThai == "Chờ sửa chữa" || y.TrangThai == "Đã sửa chữa"));
        var otherSchedules = await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau != request.MaYeuCau && l.YeuCauSuaChua!.MaThietBi == request.MaThietBi && l.TrangThai == "Đã lên lịch");
        if (!otherRequests && !otherSchedules) request.ThietBi!.TrangThai = "Ngừng sử dụng";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Đã xác nhận kết quả không sửa được.";
        return RedirectToAction(nameof(Index));
    }
}

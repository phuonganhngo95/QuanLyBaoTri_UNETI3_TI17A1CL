using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class LichSuaChuaController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILichSuaChuaService _service;
    private readonly ITiepNhanYeuCauService _tiepNhanService;
    public LichSuaChuaController(AppDbContext context, ILichSuaChuaService service, ITiepNhanYeuCauService tiepNhanService)
    {
        _context = context;
        _service = service;
        _tiepNhanService = tiepNhanService;
    }

    // Cảnh báo tải công việc của kỹ thuật viên khi lập/sửa lịch (JSON).
    // Đặt tại đây để cả Admin lẫn Điều phối (hai vai trò được lập lịch) đều gọi được.
    [HttpGet]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> KiemTraTai(int maKyThuatVien)
    {
        if (maKyThuatVien <= 0) return BadRequest();
        return Json(await _tiepNhanService.KiemTraTaiKyThuatVienAsync(maKyThuatVien));
    }

    private string? VaiTro => HttpContext.Session.GetString("VaiTro");
    private bool CoQuyenQuanLy => VaiTro is "Admin" or "Điều phối kỹ thuật";

    private async Task NapYeuCauCoTheLapLich(int? selected = null)
    {
        var rows = await _context.YeuCauSuaChua
            .Where(y => selected.HasValue
                ? y.MaYeuCau == selected.Value
                : y.TrangThai == "Đã tiếp nhận")
            .OrderBy(y => y.MaYeuCau)
            .Select(y => new { y.MaYeuCau, Text = $"#{y.MaYeuCau} - {y.ThietBi.TenThietBi} ({y.ThietBi.SoSeri})" })
            .ToListAsync();
        ViewBag.MaYeuCau = new SelectList(rows, "MaYeuCau", "Text", selected);
    }

    private async Task<List<KyThuatVien>> GetDanhSachKyThuatVienAsync()
    {
        return await _context.KyThuatVien
            .AsNoTracking()
            .Where(k => k.TrangThai == "Hoạt động"
                     && k.TaiKhoan != null
                     && k.TaiKhoan.TrangThai == "Hoạt động"
                     && k.TaiKhoan.VaiTro == "Kỹ thuật viên")
            .OrderBy(k => k.HoTen)
            .ToListAsync();
    }

    private async Task NapDanhSachKyThuatVienAsync(int? selected = null)
    {
        var kyThuatViens = await GetDanhSachKyThuatVienAsync();
        ViewBag.KyThuatVien = new SelectList(kyThuatViens, "MaKyThuatVien", "HoTen", selected);
    }

    private async Task<bool> CoLichChong(LichSuaChua lich, int maThietBi, int? excludeId = null) =>
        await _context.LichSuaChua.AnyAsync(x => x.TrangThai != "Đã hủy" &&
            x.MaLich != excludeId && x.ThoiGianBatDau < lich.ThoiGianKetThuc &&
            x.ThoiGianKetThuc > lich.ThoiGianBatDau &&
            (x.MaKyThuatVien == lich.MaKyThuatVien || x.YeuCauSuaChua!.MaThietBi == maThietBi));

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên", "Người dùng")]
    public async Task<IActionResult> Index(int page = 1, string? status = null, string sort = "newest")
    {
        status = status is "Đã lên lịch" or "Đã hoàn thành" or "Đã hủy" ? status : null;
        sort = sort == "oldest" ? "oldest" : "newest";
        ViewBag.CoQuyenQuanLy = CoQuyenQuanLy;
        ViewBag.LaKyThuatVien = VaiTro == "Kỹ thuật viên";
        ViewBag.ScheduleStatus = status;
        ViewBag.ScheduleSort = sort;

        if (VaiTro == "Kỹ thuật viên")
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (maTaiKhoan is null) return StatusCode(403);

            var kyThuatVien = await _service.GetTechnicianByAccountAsync(maTaiKhoan.Value);
            if (kyThuatVien == null) return NotFound("Tài khoản chưa được liên kết với hồ sơ kỹ thuật viên.");
            var paged = await _service.GetSchedulesAsync(VaiTro, maTaiKhoan, page, status, sort);

            ViewBag.CurrentPage = paged.CurrentPage;
            ViewBag.TotalRecords = paged.TotalRecords;
            ViewBag.TotalPages = paged.TotalPages;
            return View("~/Views/KyThuatVien/Index.cshtml", new KyThuatVienViewModel
            {
                KyThuatVien = kyThuatVien,
                LichSuaChuas = paged.Items.ToList(),
                CurrentPage = paged.CurrentPage,
                TotalRecords = paged.TotalRecords
            });
        }
        var result = await _service.GetSchedulesAsync(VaiTro, HttpContext.Session.GetInt32("MaTaiKhoan"), page, status, sort);
        ViewBag.CurrentPage = result.CurrentPage;
        ViewBag.TotalRecords = result.TotalRecords;
        ViewBag.TotalPages = result.TotalPages;
        return View(result.Items);
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên", "Người dùng")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua
            .Include(l => l.KyThuatVien)
            .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.NguoiYeuCau)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (!CoQuyenQuanLy)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var coQuyenXem = VaiTro == "Kỹ thuật viên"
                ? schedule.KyThuatVien?.MaTaiKhoan == maTaiKhoan
                : schedule.YeuCauSuaChua?.NguoiYeuCau?.MaTaiKhoan == maTaiKhoan;
            if (!coQuyenXem) return StatusCode(403);
        }
        ViewBag.LaKyThuatVien = VaiTro == "Kỹ thuật viên";
        return View(schedule);
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Create(int? maYeuCau)
    {
        await NapYeuCauCoTheLapLich(maYeuCau);
        await NapDanhSachKyThuatVienAsync();
        ViewBag.YeuCauCoDinh = maYeuCau.HasValue;
        if (maYeuCau.HasValue)
        {
            ViewBag.YeuCauHienThi = await _context.YeuCauSuaChua
                .Where(y => y.MaYeuCau == maYeuCau.Value)
                .Select(y => $"#{y.MaYeuCau} - {y.ThietBi.TenThietBi} ({y.ThietBi.SoSeri})")
                .FirstOrDefaultAsync();
        }
        return View(new LichSuaChua { MaYeuCau = maYeuCau ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Create([Bind("MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,MaKyThuatVien,DiaDiem,GhiChu")] LichSuaChua input, bool yeuCauCoDinh = false)
    {
        var request = await _context.YeuCauSuaChua.Include(y => y.ThietBi).FirstOrDefaultAsync(y => y.MaYeuCau == input.MaYeuCau);
        if (request == null || request.TrangThai != "Đã tiếp nhận")
            ModelState.AddModelError(nameof(input.MaYeuCau), "Chỉ yêu cầu ở trạng thái 'Đã tiếp nhận' mới được lập lịch.");
        if (request != null && await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau == request.MaYeuCau && l.TrangThai != "Đã hủy"))
            ModelState.AddModelError(nameof(input.MaYeuCau), "Yêu cầu này đã có lịch đang hiệu lực.");
        var kyThuatViens = await GetDanhSachKyThuatVienAsync();
        if (!kyThuatViens.Any(k => k.MaKyThuatVien == input.MaKyThuatVien))
            ModelState.AddModelError(nameof(input.MaKyThuatVien), "Vui lòng chọn kỹ thuật viên đang hoạt động.");
        if (request != null && await CoLichChong(input, request.MaThietBi))
            ModelState.AddModelError(string.Empty, "Kỹ thuật viên hoặc thiết bị đã có lịch trùng thời gian.");
        if (!ModelState.IsValid || request == null)
        {
            await NapYeuCauCoTheLapLich(input.MaYeuCau);
            ViewBag.KyThuatVien = new SelectList(kyThuatViens, "MaKyThuatVien", "HoTen", input.MaKyThuatVien);
            ViewBag.YeuCauCoDinh = yeuCauCoDinh;
            if (yeuCauCoDinh && request != null)
                ViewBag.YeuCauHienThi = $"#{request.MaYeuCau} - {request.ThietBi.TenThietBi} ({request.ThietBi.SoSeri})";
            return View(input);
        }

        input.TrangThai = "Đã lên lịch";
        request.TrangThai = "Chờ sửa chữa";
        request.ThietBi.TrangThai = "Đang sửa chữa";
        _context.LichSuaChua.Add(input);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã lập lịch sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua.Include(l => l.YeuCauSuaChua).FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
            return BadRequest("Không thể sửa lịch đã hoàn thành, đã hủy hoặc không còn chờ sửa chữa.");
        await NapDanhSachKyThuatVienAsync(schedule.MaKyThuatVien);
        return View(schedule);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int id, [Bind("MaLich,MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,MaKyThuatVien,DiaDiem,GhiChu")] LichSuaChua input)
    {
        if (id != input.MaLich) return NotFound();
        var schedule = await _context.LichSuaChua.Include(l => l.YeuCauSuaChua).FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
            return BadRequest("Không thể sửa lịch đã hoàn thành, đã hủy hoặc không còn chờ sửa chữa.");

        input.MaYeuCau = schedule.MaYeuCau;
        ModelState.Remove(nameof(input.MaYeuCau));
        var kyThuatViens = await GetDanhSachKyThuatVienAsync();
        if (!kyThuatViens.Any(k => k.MaKyThuatVien == input.MaKyThuatVien))
            ModelState.AddModelError(nameof(input.MaKyThuatVien), "Vui lòng chọn kỹ thuật viên đang hoạt động.");
        if (!TryValidateModel(input))
        {
            ViewBag.KyThuatVien = new SelectList(kyThuatViens, "MaKyThuatVien", "HoTen", input.MaKyThuatVien);
            return View(input);
        }
        var deviceId = schedule.YeuCauSuaChua.MaThietBi;
        if (await CoLichChong(input, deviceId, schedule.MaLich))
        {
            ModelState.AddModelError(string.Empty, "Kỹ thuật viên hoặc thiết bị đã có lịch trùng thời gian.");
            ViewBag.KyThuatVien = new SelectList(kyThuatViens, "MaKyThuatVien", "HoTen", input.MaKyThuatVien);
            return View(input);
        }
        schedule.ThoiGianBatDau = input.ThoiGianBatDau;
        schedule.ThoiGianKetThuc = input.ThoiGianKetThuc;
        schedule.MaKyThuatVien = input.MaKyThuatVien;
        schedule.DiaDiem = input.DiaDiem;
        schedule.GhiChu = input.GhiChu;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật lịch sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua.Include(l => l.KyThuatVien).Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
            return BadRequest("Không thể hủy lịch đã hoàn thành hoặc không còn hoạt động.");
        return View(schedule);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var schedule = await _context.LichSuaChua.Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy lịch sửa chữa cần hủy.";
            return RedirectToAction(nameof(Index));
        }
        var request = schedule.YeuCauSuaChua;
        var hasResult = request != null && await _context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == request.MaYeuCau);
        if (schedule.TrangThai != "Đã lên lịch" || request == null || request.TrangThai != "Chờ sửa chữa" || hasResult)
        {
            TempData["ErrorMessage"] = "Không thể hủy lịch đã hoàn thành hoặc đã ghi nhận kết quả.";
            return RedirectToAction(nameof(Index));
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        schedule.TrangThai = "Đã hủy";
        request.TrangThai = "Đã tiếp nhận";
        var otherRequests = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == request.MaThietBi && y.MaYeuCau != request.MaYeuCau &&
            (y.TrangThai == "Chờ tiếp nhận" || y.TrangThai == "Đã tiếp nhận" || y.TrangThai == "Chờ sửa chữa" || y.TrangThai == "Đã sửa chữa"));
        var otherSchedules = await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau != request.MaYeuCau && l.YeuCauSuaChua!.MaThietBi == request.MaThietBi && l.TrangThai == "Đã lên lịch");
        if (!otherRequests && !otherSchedules && request.ThietBi.TrangThai == "Đang sửa chữa")
            request.ThietBi.TrangThai = "Đang sử dụng";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Đã hủy lịch; yêu cầu đã được trả về trạng thái 'Đã tiếp nhận'.";
        return RedirectToAction(nameof(Index));
    }
}

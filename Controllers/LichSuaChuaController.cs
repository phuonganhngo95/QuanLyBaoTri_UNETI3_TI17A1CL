using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class LichSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public LichSuaChuaController(AppDbContext context) => _context = context;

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

    public async Task<IActionResult> Index()
    {
        ViewBag.CoQuyenQuanLy = CoQuyenQuanLy;
        ViewBag.LaKyThuatVien = VaiTro == "Kỹ thuật viên";
        var query = _context.LichSuaChua.Include(l => l.KyThuatVien).Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).AsNoTracking();
        if (!CoQuyenQuanLy)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            if (VaiTro == "Kỹ thuật viên")
                query = query.Where(l => l.KyThuatVien!.MaTaiKhoan == maTaiKhoan);
            else
                query = query.Where(l => l.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == maTaiKhoan);
        }
        return View(await query.OrderByDescending(l => l.ThoiGianBatDau).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua.Include(l => l.KyThuatVien).Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (!CoQuyenQuanLy)
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var coQuyenXem = VaiTro == "Kỹ thuật viên"
                ? schedule.KyThuatVien?.MaTaiKhoan == maTaiKhoan
                : schedule.YeuCauSuaChua?.NguoiYeuCau.MaTaiKhoan == maTaiKhoan;
            if (!coQuyenXem) return Forbid();
        }
        ViewBag.LaKyThuatVien = VaiTro == "Kỹ thuật viên";
        return View(schedule);
    }

    public async Task<IActionResult> Create(int? maYeuCau)
    {
        if (!CoQuyenQuanLy) return Forbid();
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
    public async Task<IActionResult> Create([Bind("MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,MaKyThuatVien,DiaDiem,GhiChu")] LichSuaChua input, bool yeuCauCoDinh = false)
    {
        if (!CoQuyenQuanLy) return Forbid();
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

        await using var transaction = await _context.Database.BeginTransactionAsync();
        input.TrangThai = "Đã lên lịch";
        request.TrangThai = "Chờ sửa chữa";
        request.ThietBi.TrangThai = "Đang sửa chữa";
        _context.LichSuaChua.Add(input);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Đã lập lịch sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (!CoQuyenQuanLy) return Forbid();
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua.FindAsync(id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch") return BadRequest("Không thể sửa lịch đã hoàn thành hoặc đã hủy.");
        await NapDanhSachKyThuatVienAsync(schedule.MaKyThuatVien);
        return View(schedule);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaLich,MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,MaKyThuatVien,DiaDiem,GhiChu")] LichSuaChua input)
    {
        if (!CoQuyenQuanLy) return Forbid();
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

    public async Task<IActionResult> Delete(int? id)
    {
        if (!CoQuyenQuanLy) return Forbid();
        if (id == null) return NotFound();
        var schedule = await _context.LichSuaChua.Include(l => l.KyThuatVien).Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
            return BadRequest("Không thể hủy lịch đã hoàn thành hoặc không còn hoạt động.");
        return View(schedule);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!CoQuyenQuanLy) return Forbid();
        var schedule = await _context.LichSuaChua.Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        var request = schedule.YeuCauSuaChua;
        var hasResult = request != null && await _context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == request.MaYeuCau);
        if (schedule.TrangThai != "Đã lên lịch" || request == null || request.TrangThai != "Chờ sửa chữa" || hasResult)
            return BadRequest("Không thể hủy lịch đã hoàn thành hoặc đã ghi nhận kết quả.");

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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HoanThanh(int id)
    {
        if (!CoQuyenQuanLy) return Forbid();
        var schedule = await _context.LichSuaChua.Include(l => l.YeuCauSuaChua)
            .FirstOrDefaultAsync(l => l.MaLich == id);
        if (schedule == null) return NotFound();
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa" ||
            !await _context.LichSuaChua.AnyAsync(l => l.MaLich == id && l.MaYeuCau == schedule.YeuCauSuaChua.MaYeuCau && l.TrangThai != "Đã hủy"))
            return BadRequest("Chỉ lịch hợp lệ đang chờ sửa chữa mới được hoàn thành.");
        if (schedule.ThoiGianBatDau > DateTime.Now) return BadRequest("Chưa đến thời gian bắt đầu sửa chữa.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        schedule.TrangThai = "Đã hoàn thành";
        schedule.YeuCauSuaChua.TrangThai = "Đã sửa chữa";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Đã hoàn thành phiên sửa chữa. Có thể ghi nhận kết quả cuối cùng.";
        return RedirectToAction(nameof(Index));
    }
}

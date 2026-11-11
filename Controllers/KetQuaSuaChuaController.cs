using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class KetQuaSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public KetQuaSuaChuaController(AppDbContext context) => _context = context;

    private string? VaiTro => HttpContext.Session.GetString("VaiTro");
    private bool CoQuyenQuanLy => VaiTro is "Admin" or "Điều phối kỹ thuật";
    private bool LaKyThuatVien => VaiTro == "Kỹ thuật viên";
    private int? MaTaiKhoan => HttpContext.Session.GetInt32("MaTaiKhoan");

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

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên", "Người dùng")]
    public async Task<IActionResult> Index(string? sort)
    {
        sort = sort switch
        {
            "cost-asc" => "cost-asc",
            "cost-desc" => "cost-desc",
            _ => "newest"
        };
        ViewBag.Sort = sort;
        ViewBag.CoQuyenQuanLy = CoQuyenQuanLy;
        ViewBag.LaDieuPhoi = VaiTro == "Điều phối kỹ thuật";
        ViewBag.LaKyThuatVien = LaKyThuatVien;
        var query = _context.KetQuaSuaChua.Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi).AsNoTracking();
        if (LaKyThuatVien)
        {
            if (MaTaiKhoan is null) return StatusCode(403);
            var maKyThuatVien = await _context.KyThuatVien.AsNoTracking()
                .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
                .Select(k => (int?)k.MaKyThuatVien)
                .FirstOrDefaultAsync();
            if (maKyThuatVien is null) return BadRequest("Tài khoản chưa được liên kết với hồ sơ kỹ thuật viên.");
            query = query.Where(k => k.YeuCauSuaChua!.LichSuaChuas.Any(l => l.MaKyThuatVien == maKyThuatVien.Value));
        }
        else if (!CoQuyenQuanLy)
        {
            query = query.Where(k => k.YeuCauSuaChua!.NguoiYeuCau.MaTaiKhoan == MaTaiKhoan);
        }
        var orderedQuery = sort switch
        {
            "cost-asc" => query.OrderBy(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            "cost-desc" => query.OrderByDescending(k => k.ChiPhiLinhKien + k.ChiPhiNhanCong).ThenByDescending(k => k.NgayCapNhat),
            _ => query.OrderByDescending(k => k.NgayCapNhat)
        };
        return View(await orderedQuery.ToListAsync());
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên", "Người dùng")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var result = await _context.KetQuaSuaChua
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.LichSuaChuas)
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.NguoiYeuCau)
            .FirstOrDefaultAsync(k => k.MaKetQua == id);
        if (result == null) return NotFound();
        if (LaKyThuatVien)
        {
            if (MaTaiKhoan is null) return StatusCode(403);
            var maKyThuatVien = await _context.KyThuatVien.AsNoTracking()
                .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
                .Select(k => (int?)k.MaKyThuatVien)
                .FirstOrDefaultAsync();
            var duocPhanCong = maKyThuatVien.HasValue &&
                result.YeuCauSuaChua?.LichSuaChuas.Any(l => l.MaKyThuatVien == maKyThuatVien.Value) == true;
            if (!duocPhanCong)
                return StatusCode(403);
        }
        else if (!CoQuyenQuanLy && result.YeuCauSuaChua?.NguoiYeuCau?.MaTaiKhoan != MaTaiKhoan) return StatusCode(403);
        ViewBag.CoTheSua = CoQuyenQuanLy || LaKyThuatVien;
        ViewBag.ChoXacNhan = VaiTro == "Điều phối kỹ thuật" && result.KetQua == "Không sửa được" && result.YeuCauSuaChua?.TrangThai == "Đã sửa chữa";
        return View(result);
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var result = await _context.KetQuaSuaChua
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.LichSuaChuas)
            .FirstOrDefaultAsync(k => k.MaKetQua == id.Value);
        if (result == null) return NotFound();
        if (!await CoTheSua(result)) return StatusCode(403);

        ViewBag.MaKetQua = result.MaKetQua;
        ViewBag.MaYeuCau = result.MaYeuCau;
        ViewBag.TenThietBi = result.YeuCauSuaChua?.ThietBi?.TenThietBi;
        return View(new KetQuaSuaChuaEditViewModel
        {
            NguyenNhan = result.NguyenNhan,
            CachKhacPhuc = result.CachKhacPhuc,
            ChiPhiLinhKien = result.ChiPhiLinhKien,
            ChiPhiNhanCong = result.ChiPhiNhanCong,
            KetQua = result.KetQua
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Edit(int id, KetQuaSuaChuaEditViewModel input)
    {
        var result = await _context.KetQuaSuaChua
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .Include(k => k.YeuCauSuaChua).ThenInclude(y => y!.LichSuaChuas)
            .FirstOrDefaultAsync(k => k.MaKetQua == id);
        if (result == null) return NotFound();
        if (!await CoTheSua(result)) return StatusCode(403);
        var previousMaThietBi = result.YeuCauSuaChua?.MaThietBi;

        ViewBag.MaKetQua = result.MaKetQua;
        ViewBag.MaYeuCau = result.MaYeuCau;
        ViewBag.TenThietBi = result.YeuCauSuaChua?.ThietBi?.TenThietBi;

        if (input.KetQua == "Không sửa được")
        {
            input.ChiPhiLinhKien = 0m;
            input.ChiPhiNhanCong = 0m;
            ModelState.Remove(nameof(input.ChiPhiLinhKien));
            ModelState.Remove(nameof(input.ChiPhiNhanCong));
        }

        if (!ModelState.IsValid) return View(input);

        result.NguyenNhan = input.NguyenNhan.Trim();
        result.CachKhacPhuc = input.CachKhacPhuc.Trim();
        result.ChiPhiLinhKien = input.ChiPhiLinhKien;
        result.ChiPhiNhanCong = input.ChiPhiNhanCong;
        result.KetQua = input.KetQua;

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.SaveChangesAsync();
        await DongBoTrangThaiThietBi(previousMaThietBi, result.YeuCauSuaChua?.MaThietBi);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Đã cập nhật kết quả sửa chữa.";
        return RedirectToAction(nameof(Details), new { id = result.MaKetQua });
    }

    private async Task<bool> CoTheSua(KetQuaSuaChua result)
    {
        if (CoQuyenQuanLy) return true;
        if (MaTaiKhoan is null) return false;

        var maKyThuatVien = await _context.KyThuatVien.AsNoTracking()
            .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
            .Select(k => (int?)k.MaKyThuatVien)
            .FirstOrDefaultAsync();
        return maKyThuatVien.HasValue && result.YeuCauSuaChua?.LichSuaChuas
            .Any(l => l.MaKyThuatVien == maKyThuatVien.Value) == true;
    }

    private async Task DongBoTrangThaiThietBi(params int?[] maThietBiValues)
    {
        var maThietBi = maThietBiValues
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
        if (maThietBi.Count == 0) return;

        var thietBis = await _context.ThietBi
            .Where(t => maThietBi.Contains(t.MaThietBi))
            .ToListAsync();
        var latestResults = await _context.KetQuaSuaChua
            .Where(k => k.YeuCauSuaChua != null && maThietBi.Contains(k.YeuCauSuaChua.MaThietBi))
            .OrderByDescending(k => k.NgayCapNhat)
            .ThenByDescending(k => k.MaKetQua)
            .Select(k => new { k.YeuCauSuaChua!.MaThietBi, k.KetQua })
            .ToListAsync();

        foreach (var thietBi in thietBis)
        {
            var latest = latestResults.FirstOrDefault(k => k.MaThietBi == thietBi.MaThietBi);
            if (latest == null) continue;

            thietBi.TrangThai = latest.KetQua == "Hoàn thành"
                ? "Đang sử dụng"
                : "Ngừng sử dụng";
        }
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Create(int? maLich)
    {
        if (LaKyThuatVien)
        {
            if (MaTaiKhoan is null) return RedirectToAction("Index", "Login");
            if (maLich is null) return BadRequest("Vui lòng chọn lịch sửa chữa.");
            var technicianId = await _context.KyThuatVien.AsNoTracking()
                .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
                .Select(k => (int?)k.MaKyThuatVien)
                .FirstOrDefaultAsync();
            if (technicianId is null)
                return BadRequest("Tài khoản kỹ thuật viên chưa được liên kết với hồ sơ kỹ thuật viên.");

            var schedule = await _context.LichSuaChua.AsNoTracking()
                .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
                .FirstOrDefaultAsync(l => l.MaLich == maLich && l.MaKyThuatVien == technicianId.Value);
            if (schedule == null) return NotFound("Không tìm thấy lịch được giao hoặc lịch không thuộc kỹ thuật viên này.");
            if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
                return BadRequest("Lịch này không còn chờ kỹ thuật viên xác nhận kết quả.");
            if (schedule.ThoiGianBatDau > DateTime.Now)
                return BadRequest("Chưa đến thời gian bắt đầu sửa chữa.");

            ViewBag.LaKyThuatVien = true;
            ViewBag.TenThietBi = schedule.YeuCauSuaChua.ThietBi?.TenThietBi;
            ViewBag.ThoiGian = schedule.ThoiGianBatDau.ToString("dd/MM/yyyy HH:mm");
            return View(new KetQuaSuaChuaCreateViewModel { MaYeuCau = schedule.MaYeuCau, MaLich = schedule.MaLich });
        }

        await NapLuaChon(null, maLich);
        return View(new KetQuaSuaChuaCreateViewModel { MaLich = maLich ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Create(KetQuaSuaChuaCreateViewModel input)
    {
        if (input.KetQua == "Không sửa được")
        {
            input.ChiPhiLinhKien = 0m;
            input.ChiPhiNhanCong = 0m;
            ModelState.Remove(nameof(input.ChiPhiLinhKien));
            ModelState.Remove(nameof(input.ChiPhiNhanCong));
        }

        var schedule = await _context.LichSuaChua
            .Include(l => l.KyThuatVien)
            .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .FirstOrDefaultAsync(l => l.MaLich == input.MaLich);
        var request = await _context.YeuCauSuaChua.Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y => y.MaYeuCau == input.MaYeuCau);

        if (LaKyThuatVien)
        {
            if (MaTaiKhoan is null || schedule?.KyThuatVien?.MaTaiKhoan != MaTaiKhoan.Value)
                return StatusCode(403);
            if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa")
                ModelState.AddModelError(nameof(input.MaLich), "Lịch này không còn chờ sửa chữa.");
            if (schedule.ThoiGianBatDau > DateTime.Now)
                ModelState.AddModelError(nameof(input.MaLich), "Chưa đến thời gian bắt đầu sửa chữa.");
            if (request?.MaYeuCau != schedule.MaYeuCau)
                ModelState.AddModelError(nameof(input.MaYeuCau), "Yêu cầu không khớp với lịch được giao.");
            ViewBag.LaKyThuatVien = true;
            ViewBag.TenThietBi = schedule.YeuCauSuaChua?.ThietBi?.TenThietBi;
            ViewBag.ThoiGian = schedule.ThoiGianBatDau.ToString("dd/MM/yyyy HH:mm");
        }
        else
        {
            if (request == null || request.TrangThai != "Đã sửa chữa")
                ModelState.AddModelError(nameof(input.MaYeuCau), "Chỉ yêu cầu ở trạng thái 'Đã sửa chữa' mới nhận kết quả cuối cùng.");
            if (schedule == null || schedule.TrangThai != "Đã hoàn thành" || schedule.MaYeuCau != input.MaYeuCau)
                ModelState.AddModelError(nameof(input.MaLich), "Lịch phải hoàn thành và thuộc yêu cầu đã chọn.");
        }
        if (await _context.KetQuaSuaChua.AnyAsync(k => k.MaYeuCau == input.MaYeuCau))
            ModelState.AddModelError(nameof(input.MaYeuCau), "Yêu cầu này đã có kết quả sửa chữa.");
        if (!ModelState.IsValid || request == null || schedule == null)
        {
            if (CoQuyenQuanLy) await NapLuaChon(input.MaYeuCau, input.MaLich);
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
        if (LaKyThuatVien)
            schedule!.TrangThai = "Đã hoàn thành";
        if (result.KetQua == "Hoàn thành")
        {
            request.TrangThai = "Hoàn thành";
            var otherRequests = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == request.MaThietBi && y.MaYeuCau != request.MaYeuCau &&
                (y.TrangThai == "Chờ tiếp nhận" || y.TrangThai == "Đã tiếp nhận" || y.TrangThai == "Chờ sửa chữa" || y.TrangThai == "Đã sửa chữa"));
            var otherSchedules = await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau != request.MaYeuCau && l.YeuCauSuaChua!.MaThietBi == request.MaThietBi && l.TrangThai == "Đã lên lịch");
            if (!otherRequests && !otherSchedules) request.ThietBi.TrangThai = "Đang sử dụng";
        }
        else if (LaKyThuatVien)
        {
            // Điều phối xác nhận kết quả Không sửa được trước khi ngừng sử dụng thiết bị.
            request!.TrangThai = "Đã sửa chữa";
        }
        await _context.SaveChangesAsync();
        await DongBoTrangThaiThietBi(request.MaThietBi);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = result.KetQua == "Không sửa được"
            ? "Đã ghi nhận kết quả. Thiết bị chỉ được ngừng sử dụng sau khi Điều phối kỹ thuật xác nhận."
            : "Đã ghi nhận kết quả sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> XacNhanKhongSuaDuoc(int id)
    {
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
        TempData["SuccessMessage"] = "Đã duyệt kết quả 'Không sửa được'. Thiết bị chỉ chuyển sang 'Ngừng sử dụng' khi không còn yêu cầu hoặc lịch sửa chữa khác đang xử lý.";
        return RedirectToAction(nameof(Index));
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class KetQuaSuaChuaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IKetQuaSuaChuaService _service;

    public KetQuaSuaChuaController(AppDbContext context, IKetQuaSuaChuaService service)
    {
        _context = context;
        _service = service;
    }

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
    public async Task<IActionResult> Index(string? sort, int page = 1)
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
        if (LaKyThuatVien)
        {
            if (MaTaiKhoan is null) return Forbid();
            var maKyThuatVien = await _context.KyThuatVien.AsNoTracking()
                .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
                .Select(k => (int?)k.MaKyThuatVien)
                .FirstOrDefaultAsync();
            if (maKyThuatVien is null) return BadRequest("Tài khoản chưa được liên kết với hồ sơ kỹ thuật viên.");
        }
        var paged = await _service.GetResultsAsync(sort, VaiTro, MaTaiKhoan, page);
        var summary = await _service.GetSummaryAsync(VaiTro, MaTaiKhoan);
        ViewBag.CurrentPage = paged.CurrentPage;
        ViewBag.TotalRecords = paged.TotalRecords;
        ViewBag.TotalPages = paged.TotalPages;
        ViewBag.TotalResults = summary.Total;
        ViewBag.CompletedResults = summary.Completed;
        ViewBag.UnrepairableResults = summary.Unrepairable;
        ViewBag.TotalCost = summary.TotalCost;
        return View(paged.Items);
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
        ViewBag.CoTheSua = CoQuyenQuanLy || (LaKyThuatVien && result.YeuCauSuaChua?.TrangThai != "Không sửa được");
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
        var request = result.YeuCauSuaChua;
        // Đổi kết luận (Hoàn thành <-> Không sửa được) kéo theo trạng thái yêu cầu và thiết bị,
        // nên chỉ Admin/Điều phối được đổi. Kỹ thuật viên chỉ sửa nội dung chi tiết, chi phí.
        bool doiKetLuan = input.KetQua != result.KetQua;
        if (doiKetLuan && !CoQuyenQuanLy)
            ModelState.AddModelError(nameof(input.KetQua), "Chỉ Admin hoặc Điều phối kỹ thuật được đổi kết luận sửa chữa.");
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

        // Đồng bộ trạng thái yêu cầu + thiết bị khi đổi kết luận (cùng một lần SaveChanges nên atomic)
        if (doiKetLuan && request != null)
        {
            if (input.KetQua == "Hoàn thành")
            {
                request.TrangThai = "Hoàn thành";
                await CapNhatThietBiSauKetThucAsync(request, "Đang sử dụng");
            }
            else
            {
                request.TrangThai = "Không sửa được";
                await CapNhatThietBiSauKetThucAsync(request, "Ngừng sử dụng");
            }
        }
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật kết quả sửa chữa.";
        return RedirectToAction(nameof(Details), new { id = result.MaKetQua });
    }

    private async Task<bool> CoTheSua(KetQuaSuaChua result)
    {
        if (CoQuyenQuanLy) return true;
        if (MaTaiKhoan is null) return false;
        // Điều phối đã xác nhận "Không sửa được" thì kỹ thuật viên không được sửa nữa
        if (result.YeuCauSuaChua?.TrangThai == "Không sửa được") return false;
        var maKyThuatVien = await _context.KyThuatVien.AsNoTracking()
            .Where(k => k.MaTaiKhoan == MaTaiKhoan.Value)
            .Select(k => (int?)k.MaKyThuatVien)
            .FirstOrDefaultAsync();
        return maKyThuatVien.HasValue && result.YeuCauSuaChua?.LichSuaChuas
            .Any(l => l.MaKyThuatVien == maKyThuatVien.Value) == true;
    }

    // Đặt trạng thái thiết bị sau khi yêu cầu kết thúc,
    // chỉ khi thiết bị không còn yêu cầu/lịch sửa chữa khác đang xử lý.
    private async Task CapNhatThietBiSauKetThucAsync(YeuCauSuaChua request, string trangThaiThietBi)
    {
        var thietBi = request.ThietBi
            ?? await _context.ThietBi.FirstOrDefaultAsync(t => t.MaThietBi == request.MaThietBi);
        if (thietBi == null) return;
        var otherRequests = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == request.MaThietBi && y.MaYeuCau != request.MaYeuCau &&
            (y.TrangThai == "Chờ tiếp nhận" || y.TrangThai == "Đã tiếp nhận" || y.TrangThai == "Chờ sửa chữa" || y.TrangThai == "Đã sửa chữa"));
        var otherSchedules = await _context.LichSuaChua.AnyAsync(l => l.MaYeuCau != request.MaYeuCau && l.YeuCauSuaChua!.MaThietBi == request.MaThietBi && l.TrangThai == "Đã lên lịch");
        if (!otherRequests && !otherSchedules) thietBi.TrangThai = trangThaiThietBi;
    }

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Kỹ thuật viên")]
    public async Task<IActionResult> Create(int? maLich, int? maYeuCau)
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

        // Đi từ trang chi tiết yêu cầu (chỉ có mã yêu cầu): tự chọn lịch đã hoàn thành gần nhất của yêu cầu đó
        if (maLich is null && maYeuCau.HasValue)
        {
            maLich = await _context.LichSuaChua
                .Where(l => l.MaYeuCau == maYeuCau.Value && l.TrangThai == "Đã hoàn thành")
                .OrderByDescending(l => l.ThoiGianKetThuc)
                .Select(l => (int?)l.MaLich)
                .FirstOrDefaultAsync();
        }
        await NapLuaChon(maYeuCau, maLich);
        return View(new KetQuaSuaChuaCreateViewModel { MaYeuCau = maYeuCau ?? 0, MaLich = maLich ?? 0 });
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
            await CapNhatThietBiSauKetThucAsync(request, "Đang sử dụng");
        }
        else if (LaKyThuatVien)
        {
            // Điều phối xác nhận kết quả Không sửa được trước khi ngừng sử dụng thiết bị:
            // lúc này yêu cầu chờ xác nhận, thiết bị giữ nguyên "Đang sửa chữa".
            request.TrangThai = "Đã sửa chữa";
        }
        else
        {
            // Admin/Điều phối tự nhập kết quả nên có thẩm quyền xác nhận luôn
            request.TrangThai = "Không sửa được";
            await CapNhatThietBiSauKetThucAsync(request, "Ngừng sử dụng");
        }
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

// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm YeuCauSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;

public class YeuCauSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public YeuCauSuaChuaController(AppDbContext context)
    {
        _context = context;

}
    [HttpGet]
    [PhanQuyen("Admin", "Người dùng")]
    public async Task<IActionResult> Huy(int? id)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        if (id == null)
            return NotFound();

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        if (vaiTro == "Điều phối kỹ thuật")
            return StatusCode(403);

        var truyVan = _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .Where(y => y.MaYeuCau == id.Value);

        if (vaiTro == "Admin")
        {
            // Admin chỉ được hủy yêu cầu do chính mình tạo.
            truyVan = truyVan.Where(y =>
                y.MaTaiKhoanTao == maTaiKhoan);
        }
        else if (vaiTro == "Người dùng")
        {
            var hoSo = await LayHoSoNguoiDungAsync();

            if (hoSo == null)
                return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

            // Người dùng chỉ được hủy yêu cầu thuộc hồ sơ của mình.
            truyVan = truyVan.Where(y =>
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);
        }

        var yeuCau = await truyVan.FirstOrDefaultAsync();

        if (yeuCau == null)
            return NotFound();

        bool coLichHieuLuc = await _context.LichSuaChua
            .AnyAsync(l => l.MaYeuCau == yeuCau.MaYeuCau && l.TrangThai != "Đã hủy");
        bool duocHuy = yeuCau.TrangThai == "Chờ tiếp nhận" ||
            (yeuCau.TrangThai == "Đã tiếp nhận" && !coLichHieuLuc);
        if (!duocHuy)
        {
            TempData["ThongBao"] =
                "Chỉ được hủy yêu cầu đang chờ tiếp nhận hoặc đã tiếp nhận nhưng chưa có lịch sửa chữa.";

            return RedirectToAction(nameof(Index));
        }

        return View(yeuCau);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Người dùng")]
    public async Task<IActionResult> XacNhanHuy(int id)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        if (vaiTro == "Điều phối kỹ thuật")
            return StatusCode(403);

        var truyVan = _context.YeuCauSuaChua
            .Where(y => y.MaYeuCau == id);

        if (vaiTro == "Admin")
        {
            // Admin chỉ được hủy yêu cầu do chính mình tạo.
            truyVan = truyVan.Where(y =>
                y.MaTaiKhoanTao == maTaiKhoan);
        }
        else if (vaiTro == "Người dùng")
        {
            var hoSo = await LayHoSoNguoiDungAsync();

            if (hoSo == null)
                return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

            // Người dùng chỉ được hủy yêu cầu thuộc hồ sơ của mình.
            truyVan = truyVan.Where(y =>
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);
        }

        var yeuCau = await truyVan.FirstOrDefaultAsync();

        if (yeuCau == null)
            return NotFound();

        bool coLichHieuLuc = await _context.LichSuaChua
            .AnyAsync(l => l.MaYeuCau == yeuCau.MaYeuCau && l.TrangThai != "Đã hủy");
        bool duocHuy = yeuCau.TrangThai == "Chờ tiếp nhận" ||
            (yeuCau.TrangThai == "Đã tiếp nhận" && !coLichHieuLuc);
        if (!duocHuy)
        {
            TempData["ThongBao"] =
                "Không thể hủy yêu cầu vì trạng thái đã thay đổi hoặc yêu cầu đã có lịch sửa chữa.";

            return RedirectToAction(nameof(Index));
        }

        yeuCau.TrangThai = "Đã hủy";

        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đã hủy yêu cầu thành công.";

        return RedirectToAction(nameof(Index));
    }


    private async Task NapDanhSachThietBiAsync(
    NguoiYeuCau? hoSo,
    int? maThietBiDaChon = null,
    bool laAdmin = false)
    {
        var trangThaiDangXuLy = new[]
        {
        "Chờ tiếp nhận",
        "Đã tiếp nhận",
        "Chờ sửa chữa"
    };

        // Thiết bị đã có yêu cầu sửa chữa đang xử lý
        var maThietBiDangCoYeuCau = _context.YeuCauSuaChua
            .Where(y => trangThaiDangXuLy.Contains(y.TrangThai))
            .Select(y => y.MaThietBi);

        // Thiết bị đã có lịch sửa chữa chưa hoàn thành hoặc chưa hủy
        var maThietBiDangCoLich = _context.LichSuaChua
            .Where(l =>
                l.TrangThai != "Đã hoàn thành" &&
                l.TrangThai != "Đã hủy")
            .Select(l => l.YeuCauSuaChua!.MaThietBi);

        var danhSachThietBi = await _context.ThietBi
            .Where(t =>
                (laAdmin || (hoSo != null && t.DonViQuanLy == hoSo.DonVi)) &&
                t.TrangThai == "Đang sử dụng" &&
                !maThietBiDangCoYeuCau.Contains(t.MaThietBi) &&
                !maThietBiDangCoLich.Contains(t.MaThietBi))
            .OrderBy(t => t.TenThietBi)
            .Select(t => new
            {
                t.MaThietBi,
                TenHienThi = t.MaThietBi + " - " + t.TenThietBi
            })
            .ToListAsync();

        ViewBag.DanhSachThietBi = new SelectList(
            danhSachThietBi,
            "MaThietBi",
            "TenHienThi",
            maThietBiDaChon
        );
    }

    private bool KiemTraDangNhap()
    {
        return HttpContext.Session.GetInt32("MaTaiKhoan") != null;
    }

    private string? LayVaiTro()
    {
        return HttpContext.Session.GetString("VaiTro");
    }

    private bool LaVaiTroHopLe()
    {
        var vaiTro = LayVaiTro();

        return KiemTraDangNhap() &&
               (vaiTro == "Admin" ||
                vaiTro == "Điều phối kỹ thuật" ||
                vaiTro == "Người dùng");
    }

    private async Task<NguoiYeuCau?> LayHoSoNguoiDungAsync()
{
    int? maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");

    if (maTaiKhoan == null)
        return null;

    return await _context.NguoiYeuCau
        .FirstOrDefaultAsync(n =>
            n.MaTaiKhoan == maTaiKhoan.Value &&
            n.TrangThai == "Hoạt động");
}

    // GET: YEUCAUSUACHUAS

    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
    public async Task<IActionResult> Index(string? tenNguoiYeuCau, string? tenThietBi, int? maLoaiThietBi, string? donViQuanLy, string? trangThai, string? mucDoUuTien, DateTime? ngayGuiTu, DateTime? ngayGuiDen, string? sortOrder, int trang = 1)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        const int kichThuocTrang = 10;

        if (trang < 1)
            trang = 1;

        var truyVan = _context.YeuCauSuaChua
        .AsNoTracking()
        .Include(y => y.ThietBi)
        .Include(y => y.NguoiYeuCau)
        .Include(y => y.TaiKhoanTao)
        .AsQueryable();

        // Người dùng chỉ xem yêu cầu thuộc hồ sơ của mình.
        if (vaiTro == "Người dùng")
        {
            truyVan = truyVan.Where(y =>
                y.NguoiYeuCau != null &&
                y.NguoiYeuCau.MaTaiKhoan == maTaiKhoan);
        }

        tenNguoiYeuCau = tenNguoiYeuCau?.Trim();
        tenThietBi = tenThietBi?.Trim();
        donViQuanLy = donViQuanLy?.Trim();
        if (!string.IsNullOrEmpty(tenNguoiYeuCau)) truyVan = truyVan.Where(y => y.NguoiYeuCau != null && y.NguoiYeuCau.HoTen.Contains(tenNguoiYeuCau));
        if (!string.IsNullOrEmpty(tenThietBi)) truyVan = truyVan.Where(y => y.ThietBi != null && y.ThietBi.TenThietBi.Contains(tenThietBi));
        if (!string.IsNullOrEmpty(donViQuanLy)) truyVan = truyVan.Where(y => y.ThietBi != null && y.ThietBi.DonViQuanLy == donViQuanLy);
        if (maLoaiThietBi.HasValue) truyVan = truyVan.Where(y => y.ThietBi != null && y.ThietBi.MaLoaiThietBi == maLoaiThietBi.Value);
        if (!string.IsNullOrEmpty(trangThai)) truyVan = truyVan.Where(y => y.TrangThai == trangThai);
        if (!string.IsNullOrEmpty(mucDoUuTien)) truyVan = truyVan.Where(y => y.MucDoUuTien == mucDoUuTien);
        if (ngayGuiTu.HasValue) truyVan = truyVan.Where(y => y.NgayGui >= ngayGuiTu.Value.Date);
        if (ngayGuiDen.HasValue) { var denNgay = ngayGuiDen.Value.Date.AddDays(1); truyVan = truyVan.Where(y => y.NgayGui < denNgay); }

        int tongSoBanGhi = await truyVan.CountAsync();

        int tongSoTrang = (int)Math.Ceiling(
            tongSoBanGhi / (double)kichThuocTrang);

        if (tongSoTrang > 0 && trang > tongSoTrang)
            trang = tongSoTrang;

        truyVan = sortOrder == "ngay_cu" ? truyVan.OrderBy(y => y.NgayGui) : truyVan.OrderByDescending(y => y.NgayGui);
        var danhSach = await truyVan
            .Skip((trang - 1) * kichThuocTrang)
            .Take(kichThuocTrang)
            .ToListAsync();

        ViewBag.TenNguoiYeuCau = tenNguoiYeuCau; ViewBag.TenThietBi = tenThietBi; ViewBag.MaLoaiThietBi = maLoaiThietBi; ViewBag.DonViQuanLy = donViQuanLy;
        ViewBag.TrangThaiLoc = trangThai; ViewBag.MucDoUuTienLoc = mucDoUuTien; ViewBag.NgayGuiTu = ngayGuiTu?.ToString("yyyy-MM-dd");
        ViewBag.NgayGuiDen = ngayGuiDen?.ToString("yyyy-MM-dd"); ViewBag.SortOrder = sortOrder;
        ViewBag.DanhSachLoaiThietBi = await _context.LoaiThietBi.AsNoTracking().OrderBy(x => x.TenLoaiThietBi).ToListAsync();
        ViewBag.DanhSachDonViQuanLy = await _context.ThietBi.AsNoTracking().Where(x => x.DonViQuanLy != null && x.DonViQuanLy != "").Select(x => x.DonViQuanLy!).Distinct().OrderBy(x => x).ToListAsync();
        ViewBag.TrangHienTai = trang;
        ViewBag.TongSoTrang = tongSoTrang;
        ViewBag.TongSoBanGhi = tongSoBanGhi;

        return View(danhSach);
    }


    // GET: YEUCAUSUACHUAS/Details/5
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
    public async Task<IActionResult> Details(int? id)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        if (id == null)
            return NotFound();

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        var truyVan = _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .Include(y => y.NguoiYeuCau)
            .Include(y => y.TaiKhoanTao)
            .Where(y => y.MaYeuCau == id.Value);

        if (vaiTro == "Người dùng")
        {
            truyVan = truyVan.Where(y =>
                y.NguoiYeuCau != null &&
                y.NguoiYeuCau.MaTaiKhoan == maTaiKhoan);
        }

        var yeuCau = await truyVan.FirstOrDefaultAsync();

        if (yeuCau == null)
            return NotFound();

        return View(yeuCau);
    }

    // GET: YEUCAUSUACHUAS/Create
    [PhanQuyen("Admin", "Người dùng")]
    public async Task<IActionResult> Create()
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();

        if (vaiTro == "Điều phối kỹ thuật")
            return StatusCode(403);

        bool laAdmin = vaiTro == "Admin";

        NguoiYeuCau? hoSo = null;

        if (!laAdmin)
        {
            hoSo = await LayHoSoNguoiDungAsync();

            if (hoSo == null)
                return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");
        }

        await NapDanhSachThietBiAsync(hoSo, null, laAdmin);

        return View();
    }

    // POST: YEUCAUSUACHUAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Người dùng")]
    public async Task<IActionResult> Create(
    [Bind("MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien")]
    YeuCauSuaChua yeucausuachua)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();

        if (vaiTro == "Điều phối kỹ thuật")
            return StatusCode(403);

        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        bool laAdmin = vaiTro == "Admin";

        NguoiYeuCau? hoSo = null;

        // Người dùng phải có hồ sơ hoạt động
        if (!laAdmin)
        {
            hoSo = await LayHoSoNguoiDungAsync();

            if (hoSo == null)
            {
                TempData["Loi"] =
                    "Không tìm thấy hồ sơ người yêu cầu đang hoạt động.";

                return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");
            }
        }

        var cacLoaiYeuCau = new[]
        {
        "Bảo hành",
        "Sửa chữa",
        "Bảo trì định kỳ"
    };

        if (!cacLoaiYeuCau.Contains(yeucausuachua.LoaiYeuCau))
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.LoaiYeuCau),
                "Vui lòng chọn loại yêu cầu hợp lệ.");
        }

        var cacMucUuTien = new[]
        {
        "Thấp",
        "Trung bình",
        "Cao",
        "Khẩn cấp"
    };

        if (!cacMucUuTien.Contains(yeucausuachua.MucDoUuTien))
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MucDoUuTien),
                "Vui lòng chọn mức độ ưu tiên hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(yeucausuachua.MoTaSuCo) ||
            yeucausuachua.MoTaSuCo.Trim().Length < 10)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MoTaSuCo),
                "Mô tả sự cố phải có ít nhất 10 ký tự.");
        }

        if (!ModelState.IsValid)
        {
            await NapDanhSachThietBiAsync(
                hoSo,
                yeucausuachua.MaThietBi,
                laAdmin);

            return View(yeucausuachua);
        }

        var thietBi = await _context.ThietBi
            .FirstOrDefaultAsync(t =>
                t.MaThietBi == yeucausuachua.MaThietBi);

        if (thietBi == null)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị không tồn tại.");

            await NapDanhSachThietBiAsync(hoSo, null, laAdmin);
            return View(yeucausuachua);
        }

        // Người dùng chỉ được chọn thiết bị thuộc đơn vị của mình.
        // Admin được chọn thiết bị thuộc mọi đơn vị.
        if ((!laAdmin && thietBi.DonViQuanLy != hoSo!.DonVi) ||
            thietBi.TrangThai != "Đang sử dụng")
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị không hợp lệ hoặc không đang được sử dụng.");

            await NapDanhSachThietBiAsync(
                hoSo,
                yeucausuachua.MaThietBi,
                laAdmin);

            return View(yeucausuachua);
        }

        if (yeucausuachua.LoaiYeuCau == "Bảo hành" &&
            (!thietBi.HanBaoHanh.HasValue ||
             thietBi.HanBaoHanh.Value.Date < DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.LoaiYeuCau),
                "Thiết bị đã hết hạn bảo hành hoặc không có hạn bảo hành.");

            await NapDanhSachThietBiAsync(
                hoSo,
                yeucausuachua.MaThietBi,
                laAdmin);

            return View(yeucausuachua);
        }

        var trangThaiDangXuLy = new[]
        {
        "Chờ tiếp nhận",
        "Đã tiếp nhận",
        "Chờ sửa chữa"
    };

        var coYeuCauDangXuLy = await _context.YeuCauSuaChua
            .AnyAsync(y =>
                y.MaThietBi == yeucausuachua.MaThietBi &&
                trangThaiDangXuLy.Contains(y.TrangThai));

        if (coYeuCauDangXuLy)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị đang có yêu cầu xử lý, không thể tạo yêu cầu mới.");

            await NapDanhSachThietBiAsync(
                hoSo,
                yeucausuachua.MaThietBi,
                laAdmin);

            return View(yeucausuachua);
        }

        var coLichChuaHoanThanh = await _context.LichSuaChua
            .AnyAsync(l =>
                l.YeuCauSuaChua != null &&
                l.YeuCauSuaChua.MaThietBi == yeucausuachua.MaThietBi &&
                l.TrangThai != "Đã hoàn thành" &&
                l.TrangThai != "Đã hủy");

        if (coLichChuaHoanThanh)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị đã có lịch sửa chữa chưa hoàn thành.");

            await NapDanhSachThietBiAsync(
                hoSo,
                yeucausuachua.MaThietBi,
                laAdmin);

            return View(yeucausuachua);
        }

        // Hệ thống tự thiết lập thông tin người tạo và người yêu cầu
        yeucausuachua.MaTaiKhoanTao = maTaiKhoan;
        yeucausuachua.MaNguoiYeuCau = laAdmin
            ? null
            : hoSo!.MaNguoiYeuCau;

        yeucausuachua.NgayGui = DateTime.Now;
        yeucausuachua.TrangThai = "Chờ tiếp nhận";
        yeucausuachua.NgayXuLy = null;
        yeucausuachua.NhanXetTiepNhan = null;

        _context.YeuCauSuaChua.Add(yeucausuachua);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Tạo yêu cầu sửa chữa thành công.";

        return RedirectToAction(nameof(Index));
    }


    // GET: YEUCAUSUACHUAS/Edit/5
    // Chỉ sửa được yêu cầu còn "Chờ tiếp nhận"; trạng thái do luồng nghiệp vụ quyết định, không sửa tay.
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y => y.MaYeuCau == mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }

        if (yeucausuachua.TrangThai != "Chờ tiếp nhận")
        {
            TempData["ThongBao"] = "Chỉ được sửa yêu cầu đang ở trạng thái Chờ tiếp nhận.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ThongTinThietBi = $"{yeucausuachua.ThietBi?.TenThietBi} ({yeucausuachua.ThietBi?.SoSeri})";
        return View(yeucausuachua);
    }

    // POST: YEUCAUSUACHUAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int? mayeucau, [Bind("MaYeuCau,LoaiYeuCau,MoTaSuCo,MucDoUuTien")] YeuCauSuaChua yeucausuachua)
    {
        if (mayeucau != yeucausuachua.MaYeuCau)
        {
            return NotFound();
        }

        var entity = await _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y => y.MaYeuCau == mayeucau);
        if (entity == null)
        {
            return NotFound();
        }

        if (entity.TrangThai != "Chờ tiếp nhận")
        {
            TempData["ThongBao"] = "Yêu cầu đã được xử lý nên không thể sửa nữa.";
            return RedirectToAction(nameof(Index));
        }

        var cacLoai = new[] { "Bảo hành", "Sửa chữa", "Bảo trì định kỳ" };
        var cacMuc = new[] { "Thấp", "Trung bình", "Cao", "Khẩn cấp" };
        if (!cacLoai.Contains(yeucausuachua.LoaiYeuCau))
            ModelState.AddModelError(nameof(yeucausuachua.LoaiYeuCau), "Vui lòng chọn loại yêu cầu hợp lệ.");
        if (!cacMuc.Contains(yeucausuachua.MucDoUuTien))
            ModelState.AddModelError(nameof(yeucausuachua.MucDoUuTien), "Vui lòng chọn mức độ ưu tiên hợp lệ.");
        if (string.IsNullOrWhiteSpace(yeucausuachua.MoTaSuCo) || yeucausuachua.MoTaSuCo.Trim().Length < 10)
            ModelState.AddModelError(nameof(yeucausuachua.MoTaSuCo), "Mô tả sự cố phải có ít nhất 10 ký tự.");
        if (yeucausuachua.LoaiYeuCau == "Bảo hành" &&
            (entity.ThietBi == null || !entity.ThietBi.HanBaoHanh.HasValue || entity.ThietBi.HanBaoHanh.Value.Date < DateTime.Today))
            ModelState.AddModelError(nameof(yeucausuachua.LoaiYeuCau), "Thiết bị đã hết hạn bảo hành hoặc không có hạn bảo hành.");

        if (!ModelState.IsValid)
        {
            ViewBag.ThongTinThietBi = $"{entity.ThietBi?.TenThietBi} ({entity.ThietBi?.SoSeri})";
            return View(yeucausuachua);
        }

        // Chỉ cập nhật đúng các trường được phép, giữ nguyên người tạo, thiết bị, ngày gửi, trạng thái
        entity.LoaiYeuCau = yeucausuachua.LoaiYeuCau;
        entity.MucDoUuTien = yeucausuachua.MucDoUuTien;
        entity.MoTaSuCo = yeucausuachua.MoTaSuCo.Trim();
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đã cập nhật yêu cầu sửa chữa.";
        return RedirectToAction(nameof(Index));
    }

    // GET: YEUCAUSUACHUAS/Delete/5
    [PhanQuyen("Admin")]
    public async Task<IActionResult> Delete(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua
            .FirstOrDefaultAsync(m => m.MaYeuCau == mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }

        return View(yeucausuachua);
    }

    // POST: YEUCAUSUACHUAS/Delete/5
    // Chỉ xóa yêu cầu đã kết thúc không xử lý (Đã hủy / Từ chối); các yêu cầu khác phải giữ để bảo toàn lịch sử.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? mayeucau)
    {
        var yeucausuachua = await _context.YeuCauSuaChua.FindAsync(mayeucau);
        if (yeucausuachua == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (yeucausuachua.TrangThai != "Đã hủy" && yeucausuachua.TrangThai != "Từ chối")
        {
            TempData["ThongBao"] = "Chỉ được xóa yêu cầu đã hủy hoặc bị từ chối. Các yêu cầu khác cần giữ lại để bảo toàn lịch sử sửa chữa.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.YeuCauSuaChua.Remove(yeucausuachua);
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa yêu cầu sửa chữa.";
        }
        catch (DbUpdateException)
        {
            TempData["ThongBao"] = "Không thể xóa yêu cầu vì đã có dữ liệu liên quan.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool YeuCauSuaChuaExists(int? mayeucau)
    {
        return _context.YeuCauSuaChua.Any(e => e.MaYeuCau == mayeucau);
    }
}

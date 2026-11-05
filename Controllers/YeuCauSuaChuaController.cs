// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm YeuCauSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class YeuCauSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public YeuCauSuaChuaController(AppDbContext context)
    {
        _context = context;

}
    [HttpGet]
    public async Task<IActionResult> Huy(int? id)
    {
        if (id == null)
            return NotFound();

        var hoSo = await LayHoSoNguoiDungAsync();

        if (hoSo == null)
            return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

        var yeuCau = await _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y =>
                y.MaYeuCau == id.Value &&
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);

        if (yeuCau == null)
            return NotFound();

        if (yeuCau.TrangThai != "Chờ tiếp nhận")
        {
            TempData["ThongBao"] =
                "Chỉ được hủy yêu cầu đang ở trạng thái Chờ tiếp nhận.";

            return RedirectToAction(nameof(Index));
        }

        return View(yeuCau);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhanHuy(int id)
    {
        var hoSo = await LayHoSoNguoiDungAsync();

        if (hoSo == null)
            return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

        var yeuCau = await _context.YeuCauSuaChua
            .FirstOrDefaultAsync(y =>
                y.MaYeuCau == id &&
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);

        if (yeuCau == null)
            return NotFound();

        if (yeuCau.TrangThai != "Chờ tiếp nhận")
        {
            TempData["ThongBao"] =
                "Không thể hủy yêu cầu vì trạng thái đã thay đổi.";

            return RedirectToAction(nameof(Index));
        }

        yeuCau.TrangThai = "Đã hủy";

        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đã hủy yêu cầu thành công.";

        return RedirectToAction(nameof(Index));
    }


    private async Task NapDanhSachThietBiAsync(NguoiYeuCau hoSo)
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
                t.DonViQuanLy == hoSo.DonVi &&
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
            "TenHienThi");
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

    public async Task<IActionResult> Index()
    {
        var vaiTro = HttpContext.Session.GetString("VaiTro");

        if (string.IsNullOrEmpty(vaiTro))
            return RedirectToAction("Index", "Login");

        var query = _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .AsQueryable();

        // Admin và Điều phối kỹ thuật xem toàn bộ yêu cầu
        if (vaiTro == "Admin" || vaiTro == "Điều phối kỹ thuật")
        {
            // Không cần hồ sơ người yêu cầu
        }
        // Người dùng chỉ xem yêu cầu của chính mình
        else if (vaiTro == "Người dùng")
        {
            var hoSo = await LayHoSoNguoiDungAsync();

            if (hoSo == null)
                return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

            query = query.Where(y =>
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);
        }
        else
        {
            return Forbid();
        }

        var danhSach = await query
            .OrderByDescending(y => y.NgayGui)
            .ToListAsync();

        return View(danhSach);
    }


    // GET: YEUCAUSUACHUAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var hoSo = await LayHoSoNguoiDungAsync();

        if (hoSo == null)
            return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

        var yeuCau = await _context.YeuCauSuaChua
            .Include(y => y.ThietBi)
            .FirstOrDefaultAsync(y =>
                y.MaYeuCau == id.Value &&
                y.MaNguoiYeuCau == hoSo.MaNguoiYeuCau);

        if (yeuCau == null)
            return NotFound();

        return View(yeuCau);
    }

    // GET: YEUCAUSUACHUAS/Create
    public async Task<IActionResult> Create()
    {
        var hoSo = await LayHoSoNguoiDungAsync();

        if (hoSo == null)
            return RedirectToAction("HoSoCuaToi", "NguoiYeuCau");

        await NapDanhSachThietBiAsync(hoSo);

        return View();
    }

    // POST: YEUCAUSUACHUAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien")]
    YeuCauSuaChua yeucausuachua)
    {
        // Lấy hồ sơ người yêu cầu đang đăng nhập
        var hoSo = await LayHoSoNguoiDungAsync();

        if (hoSo == null)
        {
            await NapDanhSachThietBiAsync(hoSo);
            ModelState.AddModelError(string.Empty,
                "Không tìm thấy hồ sơ người yêu cầu đang hoạt động.");
            return View(yeucausuachua);
        }

        // Kiểm tra loại yêu cầu hợp lệ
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

        // Kiểm tra mức độ ưu tiên hợp lệ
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

        // Kiểm tra mô tả sự cố tối thiểu 10 ký tự
        if (string.IsNullOrWhiteSpace(yeucausuachua.MoTaSuCo) ||
            yeucausuachua.MoTaSuCo.Trim().Length < 10)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MoTaSuCo),
                "Mô tả sự cố phải có ít nhất 10 ký tự.");
        }

        // Chỉ cho phép tạo yêu cầu khi dữ liệu hợp lệ
        if (!ModelState.IsValid)
        {
            return View(yeucausuachua);
        }

        // Tìm thiết bị
        var thietBi = await _context.ThietBi
            .FirstOrDefaultAsync(t =>
                t.MaThietBi == yeucausuachua.MaThietBi);

        if (thietBi == null)
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị không tồn tại.");
            return View(yeucausuachua);
        }

        // Thiết bị phải thuộc cùng đơn vị và đang sử dụng
        if (thietBi.DonViQuanLy != hoSo.DonVi ||
            thietBi.TrangThai != "Đang sử dụng")
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.MaThietBi),
                "Thiết bị phải thuộc đơn vị của bạn và đang được sử dụng.");
            return View(yeucausuachua);
        }

        // Nếu là yêu cầu bảo hành, thiết bị phải còn hạn bảo hành
        if (yeucausuachua.LoaiYeuCau == "Bảo hành" &&
            (!thietBi.HanBaoHanh.HasValue ||
             thietBi.HanBaoHanh.Value.Date < DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(yeucausuachua.LoaiYeuCau),
                "Thiết bị đã hết hạn bảo hành hoặc không có hạn bảo hành.");
            return View(yeucausuachua);
        }

        // Không cho tạo yêu cầu mới nếu thiết bị đang có yêu cầu xử lý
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

            await NapDanhSachThietBiAsync(hoSo);
            return View(yeucausuachua);
        }

        // Hệ thống tự thiết lập các thông tin, không lấy từ form
        yeucausuachua.MaNguoiYeuCau = hoSo.MaNguoiYeuCau;
        yeucausuachua.NgayGui = DateTime.Now;
        yeucausuachua.TrangThai = "Chờ tiếp nhận";
        yeucausuachua.NgayXuLy = null;
        yeucausuachua.NhanXetTiepNhan = null;

        _context.YeuCauSuaChua.Add(yeucausuachua);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    // GET: YEUCAUSUACHUAS/Edit/5
    public async Task<IActionResult> Edit(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua.FindAsync(mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }
        return View(yeucausuachua);
    }

    // POST: YEUCAUSUACHUAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mayeucau, [Bind("MaYeuCau,MaNguoiYeuCau,MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien,NgayGui,TrangThai,NgayXuLy,NhanXetTiepNhan,NguoiYeuCau,ThietBi,LichSuaChuas,KetQuaSuaChua")] YeuCauSuaChua yeucausuachua)
    {
        if (mayeucau != yeucausuachua.MaYeuCau)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(yeucausuachua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!YeuCauSuaChuaExists(yeucausuachua.MaYeuCau))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(yeucausuachua);
    }

    // GET: YEUCAUSUACHUAS/Delete/5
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
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mayeucau)
    {
        var yeucausuachua = await _context.YeuCauSuaChua.FindAsync(mayeucau);
        if (yeucausuachua != null)
        {
            _context.YeuCauSuaChua.Remove(yeucausuachua);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool YeuCauSuaChuaExists(int? mayeucau)
    {
        return _context.YeuCauSuaChua.Any(e => e.MaYeuCau == mayeucau);
    }
}

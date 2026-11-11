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
            return Forbid();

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
    [PhanQuyen("Admin", "Người dùng")]
    public async Task<IActionResult> XacNhanHuy(int id)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan")!.Value;

        if (vaiTro == "Điều phối kỹ thuật")
            return Forbid();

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

    public async Task<IActionResult> Index(
    string? tuKhoa,
    string? loaiYeuCau,
    string? mucDoUuTien,
    string? trangThai,
    string? sapXep,
    int trang = 1)
    {
        if (!LaVaiTroHopLe())
            return RedirectToAction("Index", "Login");

        var vaiTro = LayVaiTro();
        int maTaiKhoan = HttpContext.Session
            .GetInt32("MaTaiKhoan")!.Value;

        const int kichThuocTrang = 10;

        if (trang < 1)
            trang = 1;

        var truyVan = _context.YeuCauSuaChua
            .AsNoTracking()
            .Include(y => y.ThietBi)
            .Include(y => y.NguoiYeuCau)
            .Include(y => y.TaiKhoanTao)
            .AsQueryable();

        // 1. Người dùng chỉ xem yêu cầu thuộc hồ sơ của mình.
        if (vaiTro == "Người dùng")
        {
            truyVan = truyVan.Where(y =>
                y.NguoiYeuCau != null &&
                y.NguoiYeuCau.MaTaiKhoan == maTaiKhoan);
        }

        // 2. Tìm kiếm theo mã, thiết bị, người yêu cầu,
        // mô tả sự cố, trạng thái và loại yêu cầu.
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();

            if (int.TryParse(tuKhoa, out int maYeuCau))
            {
                truyVan = truyVan.Where(y =>
                    y.MaYeuCau == maYeuCau ||
                    (y.ThietBi != null &&
                     y.ThietBi.TenThietBi.Contains(tuKhoa)) ||
                    (y.NguoiYeuCau != null &&
                     y.NguoiYeuCau.HoTen.Contains(tuKhoa)) ||
                    y.MoTaSuCo.Contains(tuKhoa) ||
                    y.TrangThai.Contains(tuKhoa));
            }
            else
            {
                truyVan = truyVan.Where(y =>
                    (y.ThietBi != null &&
                     y.ThietBi.TenThietBi.Contains(tuKhoa)) ||
                    (y.NguoiYeuCau != null &&
                     y.NguoiYeuCau.HoTen.Contains(tuKhoa)) ||
                    y.MoTaSuCo.Contains(tuKhoa) ||
                    y.TrangThai.Contains(tuKhoa) ||
                    y.LoaiYeuCau.Contains(tuKhoa) ||
                    y.MucDoUuTien.Contains(tuKhoa));
            }
        }

        // 3. Lọc theo loại yêu cầu.
        if (!string.IsNullOrWhiteSpace(loaiYeuCau))
        {
            truyVan = truyVan.Where(y =>
                y.LoaiYeuCau == loaiYeuCau);
        }

        // 4. Lọc theo mức độ ưu tiên.
        if (!string.IsNullOrWhiteSpace(mucDoUuTien))
        {
            truyVan = truyVan.Where(y =>
                y.MucDoUuTien == mucDoUuTien);
        }

        // 5. Lọc theo trạng thái.
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            truyVan = truyVan.Where(y =>
                y.TrangThai == trangThai);
        }

        // 6. Đếm tổng số bản ghi sau khi lọc.
        int tongSoBanGhi = await truyVan.CountAsync();

        int tongSoTrang = (int)Math.Ceiling(
            tongSoBanGhi / (double)kichThuocTrang);

        if (tongSoTrang > 0 && trang > tongSoTrang)
            trang = tongSoTrang;

        // 7. Sắp xếp.
        truyVan = sapXep switch
        {
            "ngay_cu" => truyVan.OrderBy(y => y.NgayGui),
            "ma_tang" => truyVan.OrderBy(y => y.MaYeuCau),
            "ma_giam" => truyVan.OrderByDescending(y => y.MaYeuCau),
            _ => truyVan.OrderByDescending(y => y.NgayGui)
        };

        // 8. Phân trang.
        var danhSach = await truyVan
            .Skip((trang - 1) * kichThuocTrang)
            .Take(kichThuocTrang)
            .ToListAsync();

        // 9. Lấy dữ liệu thực tế để tạo các lựa chọn bộ lọc.
        ViewBag.DanhSachLoaiYeuCau = await _context.YeuCauSuaChua
            .AsNoTracking()
            .Select(y => y.LoaiYeuCau)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        ViewBag.DanhSachMucDoUuTien = await _context.YeuCauSuaChua
            .AsNoTracking()
            .Select(y => y.MucDoUuTien)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        ViewBag.DanhSachTrangThai = await _context.YeuCauSuaChua
            .AsNoTracking()
            .Select(y => y.TrangThai)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        // 10. Giữ lại điều kiện lọc trên giao diện.
        ViewBag.TuKhoa = tuKhoa;
        ViewBag.LoaiYeuCau = loaiYeuCau;
        ViewBag.MucDoUuTien = mucDoUuTien;
        ViewBag.TrangThai = trangThai;
        ViewBag.SapXep = sapXep;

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
            return Forbid();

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
            return Forbid();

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
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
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
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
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
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin")]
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

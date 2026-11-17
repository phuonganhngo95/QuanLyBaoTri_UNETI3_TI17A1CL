//Họ và tên : Đinh Xuân Hoàng
//Mã sinh viên : 23103100297
//Nội dung thực hiện : Module 2 - Controller thiết bị
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class ThietBiController : Controller
{
    private readonly AppDbContext _context;

    public ThietBiController(AppDbContext context)
    {
        _context = context;
    }

    // GET: THIETBIS
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? maLoaiThietBi,
        string? donViQuanLy,
        string? nhaSanXuat,
        string? trangThai,
        string? tinhTrangBaoHanh,
        string? sapXep,
        int trang = 1)
    {
        const int soDongMoiTrang = 10;

        var danhSachThietBi = _context.ThietBi
            .AsNoTracking()
            .Include(t => t.LoaiThietBi)
            .AsQueryable();

        // Lấy vai trò tài khoản đang đăng nhập
        var vaiTro = HttpContext.Session.GetString("VaiTro");

        // Người dùng chỉ được xem thiết bị thuộc đơn vị của mình
        if(vaiTro == "Người dùng")
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");

            if (maTaiKhoan == null)
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.MaTaiKhoan == maTaiKhoan.Value);

            if (nguoiYeuCau == null || string.IsNullOrWhiteSpace(nguoiYeuCau.DonVi))
            {
                danhSachThietBi = danhSachThietBi.Where(t => false);
            }
            else
            {
                danhSachThietBi = danhSachThietBi.Where(t => t.DonViQuanLy == nguoiYeuCau.DonVi);
            }
        }

        // Tìm theo tên thiết bị, số seri hoặc tên loại thiết bị bằng LINQ
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            danhSachThietBi = danhSachThietBi.Where(t => 
               t.TenThietBi.Contains(tuKhoa)
            || t.SoSeri.Contains(tuKhoa)
            || t.LoaiThietBi.TenLoaiThietBi.Contains(tuKhoa));
        }

        // Lọc theo loại thiết bị bằng LINQ
        if (maLoaiThietBi.HasValue)
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.MaLoaiThietBi == maLoaiThietBi.Value);
        }
        // Lọc theo đơn vị quản lý
        if (vaiTro != "Người dùng" && !string.IsNullOrWhiteSpace(donViQuanLy))
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.DonViQuanLy == donViQuanLy);
        }
        // Lọc theo nhà sản xuất
        if (!string.IsNullOrWhiteSpace(nhaSanXuat))
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.NhaSanXuat == nhaSanXuat);
        }
        // Lọc theo trạng thái
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.TrangThai == trangThai);
        }
        // Lọc theo tình trạng bảo hành
        if (tinhTrangBaoHanh == "ConBaoHanh")
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.HanBaoHanh >= DateTime.Today);
        }
        else if (tinhTrangBaoHanh == "HetBaoHanh")
        {
            danhSachThietBi = danhSachThietBi.Where(
                t => t.HanBaoHanh < DateTime.Today);
        }
        // 3. Sắp xếp
        switch (sapXep)
        {
            case "ten_az":
                danhSachThietBi = danhSachThietBi
                    .OrderBy(t => t.TenThietBi)
                    .ThenBy(t => t.MaThietBi);
                break;

            case "ten_za":
                danhSachThietBi = danhSachThietBi
                    .OrderByDescending(t => t.TenThietBi)
                    .ThenBy(t => t.MaThietBi);
                break;

            case "ngaymua_moi":
                danhSachThietBi = danhSachThietBi
                    .OrderByDescending(t => t.NgayMua)
                    .ThenBy(t => t.MaThietBi);
                break;

            case "ngaymua_cu":
                danhSachThietBi = danhSachThietBi
                    .OrderBy(t => t.NgayMua)
                    .ThenBy(t => t.MaThietBi);
                break;

            case "hanbh_tang":
                danhSachThietBi = danhSachThietBi
                    .OrderBy(t => t.HanBaoHanh)
                    .ThenBy(t => t.MaThietBi);
                break;

            case "hanbh_giam":
                danhSachThietBi = danhSachThietBi
                    .OrderByDescending(t => t.HanBaoHanh)
                    .ThenBy(t => t.MaThietBi);
                break;

            default:
                danhSachThietBi = danhSachThietBi
                    .OrderBy(t => t.MaThietBi);
                break;
        }

        // Tính tổng số bản ghi sau khi tìm kiếm và lọc
        int tongSoThietBi = await danhSachThietBi.CountAsync();
        int tongSoTrang = (int)Math.Ceiling(
            tongSoThietBi / (double)soDongMoiTrang);

        // Xử lý khi trang yêu cầu không hợp lệ
        if (tongSoTrang == 0)
        {
            trang = 1;
        }
        else
        {
            trang = Math.Clamp(trang, 1, tongSoTrang);
        }

        // Phân trang trực tiếp trên truy vấn EF Core
        var ketQua = await danhSachThietBi
            .Skip((trang - 1) * soDongMoiTrang)
            .Take(soDongMoiTrang)
            .ToListAsync();

        
        // Dữ liệu cho ô chọn loại thiết bị
        ViewBag.DanhSachLoaiThietBi = new SelectList(
            await _context.LoaiThietBi
            .AsNoTracking()
            .OrderBy(l => l.TenLoaiThietBi)
            .ToListAsync(),
            "MaLoaiThietBi",
            "TenLoaiThietBi",
            maLoaiThietBi);

        ViewBag.DanhSachDonViQuanLy = await _context.ThietBi
            .AsNoTracking()
            .Where(t => t.DonViQuanLy != null && t.DonViQuanLy != "")
            .Select(t => t.DonViQuanLy)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        ViewBag.DanhSachNhaSanXuat = await _context.ThietBi
            .AsNoTracking()
            .Where(t => t.NhaSanXuat != null && t.NhaSanXuat != "")
            .Select(t => t.NhaSanXuat)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        ViewBag.DanhSachTrangThai = new List<string>
        {
            "Đang sử dụng", "Đang sửa chữa", "Ngừng sử dụng", "Đã thanh lý"
        };
        ViewBag.TuKhoa = tuKhoa;
        ViewBag.MaLoaiThietBi = maLoaiThietBi;
        ViewBag.DonViQuanLy = donViQuanLy;
        ViewBag.NhaSanXuat = nhaSanXuat;
        ViewBag.TinhTrangBaoHanh = tinhTrangBaoHanh;
        ViewBag.SapXep = sapXep;
        ViewBag.TrangThai = trangThai;
        ViewBag.LaNguoiDung = vaiTro == "Người dùng";
        ViewBag.TrangHienTai = trang;
        ViewBag.TongSoTrang = tongSoTrang;
        ViewBag.TongSoThietBi = tongSoThietBi;

        return View(ketQua);
    }

    // GET: THIETBIS/Details/5
    [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
    public async Task<IActionResult> Details(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi
            .AsNoTracking()
            .Include(t => t.LoaiThietBi)
            .FirstOrDefaultAsync(t => t.MaThietBi == mathietbi);

        if (thietbi == null)
        {
            return NotFound();
        }

        if (HttpContext.Session.GetString("VaiTro") == "Người dùng")
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var donViNguoiDung = await _context.NguoiYeuCau
                .AsNoTracking()
                .Where(n => n.MaTaiKhoan == maTaiKhoan)
                .Select(n => n.DonVi)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(donViNguoiDung) || thietbi.DonViQuanLy != donViNguoiDung)
            {
                return StatusCode(403);
            }
        }

        return View(thietbi);
    }

    // GET: THIETBIS/Create
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Create()
    {
        await NapDanhSachLoaiThietBi(null, chiLayDangSuDung: true);
        await NapDanhSachGoiYAsync();

        return View();
    }

    // POST: THIETBIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Create(
    [Bind("TenThietBi,MaLoaiThietBi,SoSeri,NhaSanXuat,NgayMua," +
          "HanBaoHanh,DonViQuanLy,ViTriLapDat,MoTaThongSo,GhiChu,TrangThai")]
    ThietBi thietbi)
    {
        thietbi.SoSeri = thietbi.SoSeri?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(thietbi.SoSeri) &&
            await _context.ThietBi.AnyAsync(t => t.SoSeri == thietbi.SoSeri))
        {
            ModelState.AddModelError(nameof(thietbi.SoSeri),
                "Số seri này đã tồn tại. Vui lòng nhập số seri khác.");
        }
        // Chỉ cho chọn loại thiết bị đang sử dụng
        if (!await _context.LoaiThietBi.AnyAsync(l => l.MaLoaiThietBi == thietbi.MaLoaiThietBi && l.TrangThai == "Đang sử dụng"))
        {
            ModelState.AddModelError(nameof(thietbi.MaLoaiThietBi), "Vui lòng chọn loại thiết bị đang sử dụng.");
        }
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(thietbi);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm thiết bị thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(thietbi.SoSeri), "Không thể lưu thiết bị. Số seri có thể đã được sử dụng.");
            }
        }
        await NapDanhSachLoaiThietBi(thietbi.MaLoaiThietBi, chiLayDangSuDung: true);
        await NapDanhSachGoiYAsync();
        return View(thietbi);
    }

    // GET: THIETBIS/Edit/5
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.MaThietBi == mathietbi);

        if (thietbi == null)
        {
            return NotFound();
        }

        await NapDanhSachLoaiThietBi(thietbi.MaLoaiThietBi);
        return View(thietbi);
    }

    // POST: THIETBIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Edit(int? mathietbi, [Bind("MaThietBi,TenThietBi, MaLoaiThietBi,SoSeri,NhaSanXuat,NgayMua,HanBaoHanh,DonViQuanLy,ViTriLapDat,MoTaThongSo,GhiChu,TrangThai")] ThietBi thietbi)
    {
        if (mathietbi != thietbi.MaThietBi)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var soSeri = thietbi.SoSeri.Trim();
            if (await _context.ThietBi.AnyAsync(t =>
                    t.MaThietBi != thietbi.MaThietBi && t.SoSeri == soSeri))
            {
                ModelState.AddModelError(nameof(thietbi.SoSeri), "Số seri này đã được sử dụng.");
            }

            // Kiểm tra nghiệp vụ trạng thái thiết bị khi chuyển sang Ngừng sử dụng hoặc Đã thanh lý
            if (thietbi.TrangThai == "Ngừng sử dụng" || thietbi.TrangThai == "Đã thanh lý")
            {
                var dangXuLy = QuanLyBaoTri_UNETI3_TI17A1CL.Constants.HangSoNghiepVu.TrangThaiYeuCau.DangXuLy;
                var coYeuCauDangXuLy = await _context.YeuCauSuaChua
                    .AnyAsync(y => y.MaThietBi == thietbi.MaThietBi && dangXuLy.Contains(y.TrangThai));

                if (coYeuCauDangXuLy)
                {
                    ModelState.AddModelError(nameof(thietbi.TrangThai),
                        "Không thể chuyển thiết bị sang trạng thái Ngừng sử dụng hoặc Đã thanh lý vì vẫn còn yêu cầu sửa chữa đang xử lý.");
                }
            }
            if (ModelState.IsValid)
            {

                try
                {
                    thietbi.SoSeri = soSeri;
                    _context.Update(thietbi);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật thiết bị thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThietBiExists(thietbi.MaThietBi))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(nameof(thietbi.SoSeri), "Không thể lưu thiết bị. Số seri có thể đã được sử dụng.");
                }
            }
        }
        // Nạp lại danh sách loại thiết bị khi hiển thị lỗi
        await NapDanhSachLoaiThietBi(thietbi.MaLoaiThietBi);
        return View(thietbi);
    }

    // GET: THIETBIS/Delete/5
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> Delete(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi
            .FirstOrDefaultAsync(m => m.MaThietBi == mathietbi);
        if (thietbi == null)
        {
            return NotFound();
        }

        return View(thietbi);
    }

    // POST: THIETBIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [PhanQuyen("Admin", "Điều phối kỹ thuật")]
    public async Task<IActionResult> DeleteConfirmed(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }
        
        var thietbi = await _context.ThietBi.FirstOrDefaultAsync(t => t.MaThietBi == mathietbi);
        
        if (thietbi == null)
        {
            return NotFound();
        }
        // Kiểm tra thiết bị đã có yêu cầu sửa chữa chưa
        var coYeuCauSuaChua = await _context.YeuCauSuaChua.AnyAsync(y => y.MaThietBi == mathietbi);
        if (coYeuCauSuaChua)
        {
            TempData["Error"] = "Không thể xóa thiết bị vì đã có yêu cầu sửa chữa liên quan. " +
                "Hãy giữ lại thiết bị để bảo toàn lịch sử sửa chữa.";

            return RedirectToAction(nameof(Index));
        }

        _context.ThietBi.Remove(thietbi);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đã xóa thiết bị thành công.";

        return RedirectToAction(nameof(Index));
    }

    private async Task NapDanhSachLoaiThietBi(
    int? maLoaiDaChon = null,
    bool chiLayDangSuDung = false)
    {
        var query = _context.LoaiThietBi
            .AsNoTracking()
            .AsQueryable();

        // Chỉ lấy loại thiết bị đang sử dụng khi thêm mới
        if (chiLayDangSuDung)
        {
            query = query.Where(l => l.TrangThai == "Đang sử dụng");
        }

        var danhSachLoai = await query
            .OrderBy(loai => loai.TenLoaiThietBi)
            .ToListAsync();
        var selectList = new SelectList(danhSachLoai,
            "MaLoaiThietBi", "TenLoaiThietBi", maLoaiDaChon);

        ViewBag.MaLoaiThietBi = selectList;
        ViewBag.DanhSachLoaiThietBi = selectList;
    }
    private bool ThietBiExists(int? mathietbi)
    {
        return _context.ThietBi.Any(e => e.MaThietBi == mathietbi);
    }
    private async Task NapDanhSachGoiYAsync()
    {
        ViewBag.DanhSachDonViQuanLy = await _context.NguoiYeuCau
            .AsNoTracking()
            .Where(n => !string.IsNullOrEmpty(n.DonVi))
            .Select(n => n.DonVi!)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
        ViewBag.DanhSachViTriLapDat = await _context.ThietBi
            .AsNoTracking()
            .Where(t => !string.IsNullOrEmpty(t.ViTriLapDat))
            .Select(t => t.ViTriLapDat)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
        ViewBag.DanhSachNhaSanXuat = await _context.ThietBi
            .Where(t => !string.IsNullOrEmpty(t.NhaSanXuat))
            .Select(t => t.NhaSanXuat!)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }
}

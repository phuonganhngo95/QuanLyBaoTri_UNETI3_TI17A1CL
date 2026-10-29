// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm YeuCauSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using Microsoft.AspNetCore.Http;
public class YeuCauSuaChuaController : Controller
{
    private readonly AppDbContext _context;

    public YeuCauSuaChuaController(AppDbContext context)
    {
        _context = context;
    }

    // GET: YEUCAUSUACHUAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.YeuCauSuaChua.ToListAsync());
    }

    // GET: YEUCAUSUACHUAS/Details/5
    public async Task<IActionResult> Details(int? mayeucau)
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

    // GET: YEUCAUSUACHUAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: YEUCAUSUACHUAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien")] YeuCauSuaChua yeucausuachua)
    {
        // 1. Bắt buộc đăng nhập
        int? maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
        if (maTaiKhoan == null)
            return RedirectToAction("Index", "Login");
        // 2. Tìm hồ sơ người yêu cầu của tài khoản đang đăng nhập
        var nguoiYeuCau = await _context.NguoiYeuCau
            .FirstOrDefaultAsync(n => n.MaTaiKhoan == maTaiKhoan.Value);

        if (nguoiYeuCau == null || nguoiYeuCau.TrangThai != "Hoạt động")
        {
            ModelState.AddModelError("", "Hồ sơ người yêu cầu không tồn tại hoặc chưa hoạt động.");
            return View(yeucausuachua);
        }
        // 3. Kiểm tra thông tin hồ sơ bắt buộc
        if (string.IsNullOrWhiteSpace(nguoiYeuCau.HoTen) ||
            string.IsNullOrWhiteSpace(nguoiYeuCau.DonVi) ||
            string.IsNullOrWhiteSpace(nguoiYeuCau.Email) ||
            string.IsNullOrWhiteSpace(nguoiYeuCau.SoDienThoai) ||
            string.IsNullOrWhiteSpace(nguoiYeuCau.ViTriLamViec))
        {
            ModelState.AddModelError("", "Vui lòng hoàn thiện hồ sơ cá nhân trước khi gửi yêu cầu.");
            return View(yeucausuachua);
        }
        // 4. Kiểm tra mô tả sự cố
        if (string.IsNullOrWhiteSpace(yeucausuachua.MoTaSuCo) ||
            yeucausuachua.MoTaSuCo.Trim().Length < 10)
        {
            ModelState.AddModelError(nameof(yeucausuachua.MoTaSuCo),
                "Mô tả sự cố phải có ít nhất 10 ký tự.");
            return View(yeucausuachua);
        }
        // 5. Tìm thiết bị và kiểm tra thuộc đơn vị người yêu cầu
        var thietBi = await _context.ThietBi.FirstOrDefaultAsync(t =>
        t.MaThietBi == yeucausuachua.MaThietBi &&
        t.DonViQuanLy == nguoiYeuCau.DonVi);

        if (thietBi == null)
        {
            ModelState.AddModelError(nameof(yeucausuachua.MaThietBi),
                "Thiết bị không tồn tại hoặc không thuộc đơn vị của bạn.");
            return View(yeucausuachua);
        }

        if (thietBi.TrangThai != "Đang sử dụng")
        {
            ModelState.AddModelError("",
                "Chỉ được gửi yêu cầu cho thiết bị đang sử dụng.");
            return View(yeucausuachua);
        }

        // 6. Kiểm tra loại yêu cầu hợp lệ
        if (!new[] { "Bảo hành", "Sửa chữa", "Bảo trì định kỳ" }
        .Contains(yeucausuachua.LoaiYeuCau))
        {
            ModelState.AddModelError(nameof(yeucausuachua.LoaiYeuCau),
                "Loại yêu cầu không hợp lệ.");
            return View(yeucausuachua);
        }

        // 7. Bảo hành chỉ áp dụng khi thiết bị còn hạn
        if (yeucausuachua.LoaiYeuCau == "Bảo hành" &&
            (!thietBi.HanBaoHanh.HasValue ||
            thietBi.HanBaoHanh.Value.Date < DateTime.Today))
        {
            ModelState.AddModelError(nameof(yeucausuachua.LoaiYeuCau),
                "Thiết bị đã hết hạn bảo hành, không thể chọn yêu cầu Bảo hành.");
            return View(yeucausuachua);
        }

        // 8. Không cho gửi nếu thiết bị có yêu cầu đang xử lý
        var trangThaiKetThuc = new[]
        {
            "Hoàn thành", "Không sửa được", "Từ chối", "Đã hủy"
        };

        bool dangCoYeuCau = await _context.YeuCauSuaChua
            .AnyAsync(y => y.MaThietBi == thietBi.MaThietBi &&
            !trangThaiKetThuc.Contains(y.TrangThai));

        if (dangCoYeuCau)
        {
            ModelState.AddModelError("",
                "Thiết bị đã có yêu cầu sửa chữa đang xử lý.");
            return View(yeucausuachua);
        }

        // 9. Dữ liệu quan trọng do hệ thống tự gán
        yeucausuachua.MaNguoiYeuCau = nguoiYeuCau.MaNguoiYeuCau;
        yeucausuachua.NgayGui = DateTime.Now;
        yeucausuachua.TrangThai = "Chờ tiếp nhận";
        yeucausuachua.NgayXuLy = null;
        yeucausuachua.NhanXetTiepNhan = null;

        // 10. Lưu yêu cầu
        if (!ModelState.IsValid)
            return View(yeucausuachua);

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

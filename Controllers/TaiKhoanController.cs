// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo controller TaiKhoansController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
[PhanQuyen("Admin")]
public class TaiKhoanController : Controller
{
    private readonly AppDbContext _context;

    // Giá trị hợp lệ của Vai trò / Trạng thái (khớp với SeedData và LoginController)
    private static readonly string[] VaiTroHopLe = { "Admin", "Điều phối kỹ thuật", "Kỹ thuật viên", "Người dùng" };
    private static readonly string[] TrangThaiHopLe = { "Hoạt động", "Bị khóa" };

    public TaiKhoanController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TAIKHOANS
    public async Task<IActionResult> Index()
    {
        return View(await _context.TaiKhoan.ToListAsync());
    }

    // GET: TAIKHOANS/Details?mataikhoan=5
    public async Task<IActionResult> Details(int? mataikhoan)
    {
        if (mataikhoan == null)
        {
            return NotFound();
        }

        var taikhoan = await _context.TaiKhoan
            .FirstOrDefaultAsync(m => m.MaTaiKhoan == mataikhoan);
        if (taikhoan == null)
        {
            return NotFound();
        }

        return View(taikhoan);
    }

    // GET: TAIKHOANS/Create
    public IActionResult Create()
    {
        return View(new TaiKhoan { VaiTro = string.Empty, TrangThai = "Hoạt động" });
    }

    // POST: TAIKHOANS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaTaiKhoan,TenDangNhap,MatKhau,HoTen,Email,VaiTro,TrangThai")] TaiKhoan taikhoan)
    {
        taikhoan.TenDangNhap = taikhoan.TenDangNhap?.Trim() ?? string.Empty;
        KiemTraVaiTroVaTrangThai(taikhoan);

        // Tên đăng nhập không được trùng (EF Core + LINQ)
        if (!string.IsNullOrEmpty(taikhoan.TenDangNhap))
        {
            var daTonTai = await _context.TaiKhoan
                .AnyAsync(x => x.TenDangNhap == taikhoan.TenDangNhap);

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "TenDangNhap",
                    "Tên đăng nhập đã tồn tại."
                );
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(taikhoan);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm tài khoản \"{taikhoan.TenDangNhap}\".";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                // Trường hợp hiếm: hai người cùng thêm một tên đăng nhập cùng lúc (Unique Index chặn lại)
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
            }
        }
        return View(taikhoan);
    }

    // GET: TAIKHOANS/Edit?mataikhoan=5
    public async Task<IActionResult> Edit(int? mataikhoan)
    {
        if (mataikhoan == null)
        {
            return NotFound();
        }

        var taikhoan = await _context.TaiKhoan.FindAsync(mataikhoan);
        if (taikhoan == null)
        {
            return NotFound();
        }
        return View(taikhoan);
    }

    // POST: TAIKHOANS/Edit
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mataikhoan, [Bind("MaTaiKhoan,TenDangNhap,MatKhau,HoTen,Email,VaiTro,TrangThai")] TaiKhoan taikhoan)
    {
        if (mataikhoan != taikhoan.MaTaiKhoan)
        {
            return NotFound();
        }

        taikhoan.TenDangNhap = taikhoan.TenDangNhap?.Trim() ?? string.Empty;
        KiemTraVaiTroVaTrangThai(taikhoan);

        // Tài khoản đã gắn hồ sơ kỹ thuật viên phải giữ đúng vai trò KTV.
        // Nếu không, một form thiếu lựa chọn vai trò có thể vô tình đổi KTV thành Admin.
        bool laTaiKhoanKyThuatVien = await _context.KyThuatVien
            .AnyAsync(k => k.MaTaiKhoan == taikhoan.MaTaiKhoan);
        if (laTaiKhoanKyThuatVien && taikhoan.VaiTro != "Kỹ thuật viên")
        {
            ModelState.AddModelError(nameof(taikhoan.VaiTro), "Tài khoản đã liên kết với hồ sơ kỹ thuật viên phải giữ vai trò Kỹ thuật viên.");
        }

        // Tên đăng nhập không được trùng, loại trừ chính tài khoản đang sửa
        if (!string.IsNullOrEmpty(taikhoan.TenDangNhap))
        {
            var daTonTai = await _context.TaiKhoan
                .AnyAsync(x =>
                    x.TenDangNhap == taikhoan.TenDangNhap &&
                    x.MaTaiKhoan != taikhoan.MaTaiKhoan);

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "TenDangNhap",
                    "Tên đăng nhập đã tồn tại."
                );
            }
        }

        // Admin không được tự khóa / tự hạ quyền chính mình (tránh mất quyền quản trị)
        if (HttpContext.Session.GetInt32("MaTaiKhoan") == taikhoan.MaTaiKhoan &&
            (taikhoan.VaiTro != "Admin" || taikhoan.TrangThai != "Hoạt động"))
        {
            ModelState.AddModelError(
                string.Empty,
                "Bạn không thể tự khóa hoặc tự hạ quyền tài khoản đang đăng nhập."
            );
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(taikhoan);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaiKhoanExists(taikhoan.MaTaiKhoan))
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
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
                return View(taikhoan);
            }
            TempData["Success"] = $"Đã cập nhật tài khoản \"{taikhoan.TenDangNhap}\".";
            return RedirectToAction(nameof(Index));
        }
        return View(taikhoan);
    }

    // GET: TAIKHOANS/Delete?mataikhoan=5
    public async Task<IActionResult> Delete(int? mataikhoan)
    {
        if (mataikhoan == null)
        {
            return NotFound();
        }

        var taikhoan = await _context.TaiKhoan
            .FirstOrDefaultAsync(m => m.MaTaiKhoan == mataikhoan);
        if (taikhoan == null)
        {
            return NotFound();
        }

        return View(taikhoan);
    }

    // POST: TAIKHOANS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mataikhoan)
    {
        if (mataikhoan == null)
        {
            return NotFound();
        }

        // Không cho xóa tài khoản đang đăng nhập
        if (HttpContext.Session.GetInt32("MaTaiKhoan") == mataikhoan)
        {
            TempData["Error"] = "Bạn không thể xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var taikhoan = await _context.TaiKhoan.FindAsync(mataikhoan);
        if (taikhoan != null)
        {
            try
            {
                _context.TaiKhoan.Remove(taikhoan);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa tài khoản \"{taikhoan.TenDangNhap}\".";
            }
            catch (DbUpdateException)
            {
                // Tài khoản đã gắn với Người yêu cầu (khóa ngoại Restrict) nên không xóa được
                TempData["Error"] = "Không thể xóa tài khoản vì đã có dữ liệu liên quan. Hãy chuyển trạng thái sang \"Bị khóa\" thay vì xóa.";
            }
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TaiKhoanExists(int? mataikhoan)
    {
        return _context.TaiKhoan.Any(e => e.MaTaiKhoan == mataikhoan);
    }

    // Không cho nhập Vai trò / Trạng thái tùy ý (nếu sai vai trò thì phân quyền sẽ hỏng)
    private void KiemTraVaiTroVaTrangThai(TaiKhoan taikhoan)
    {
        if (!string.IsNullOrEmpty(taikhoan.VaiTro) && !VaiTroHopLe.Contains(taikhoan.VaiTro))
        {
            ModelState.AddModelError("VaiTro", "Vai trò không hợp lệ.");
        }
        if (!TrangThaiHopLe.Contains(taikhoan.TrangThai))
        {
            ModelState.AddModelError("TrangThai", "Trạng thái không hợp lệ.");
        }
    }
}

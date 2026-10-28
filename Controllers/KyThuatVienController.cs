using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class KyThuatVienController : Controller
{
    private readonly AppDbContext _context;

    public KyThuatVienController(AppDbContext context) => _context = context;

    private bool LaKyThuatVien => HttpContext.Session.GetString("VaiTro") == "Kỹ thuật viên";
    private int? MaTaiKhoan => HttpContext.Session.GetInt32("MaTaiKhoan");

    public async Task<IActionResult> Index()
    {
        if (!LaKyThuatVien || MaTaiKhoan is null) return Forbid();

        var kyThuatVien = await _context.KyThuatVien.AsNoTracking()
            .FirstOrDefaultAsync(k => k.MaTaiKhoan == MaTaiKhoan.Value);
        if (kyThuatVien == null) return NotFound("Tài khoản chưa được liên kết với hồ sơ kỹ thuật viên.");

        var lichSuaChuas = await _context.LichSuaChua.AsNoTracking()
            .Where(l => l.MaKyThuatVien == kyThuatVien.MaKyThuatVien)
            .Include(l => l.YeuCauSuaChua).ThenInclude(y => y!.ThietBi)
            .OrderByDescending(l => l.ThoiGianBatDau)
            .ToListAsync();

        return View(new KyThuatVienViewModel { KyThuatVien = kyThuatVien, LichSuaChuas = lichSuaChuas });
    }

}

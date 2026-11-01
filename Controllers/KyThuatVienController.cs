using Microsoft.AspNetCore.Mvc;

public class KyThuatVienController : Controller
{
    private readonly AppDbContext _context;

    public KyThuatVienController(AppDbContext context) => _context = context;

    private bool LaKyThuatVien => HttpContext.Session.GetString("VaiTro") == "Kỹ thuật viên";
    private int? MaTaiKhoan => HttpContext.Session.GetInt32("MaTaiKhoan");

    public async Task<IActionResult> Index()
    {
        if (!LaKyThuatVien || MaTaiKhoan is null) return Forbid();
        return RedirectToAction("Index", "LichSuaChua");
    }

}

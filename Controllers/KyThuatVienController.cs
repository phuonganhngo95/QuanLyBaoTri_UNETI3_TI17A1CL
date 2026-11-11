using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;

public class KyThuatVienController : Controller
{
    private readonly AppDbContext _context;

    public KyThuatVienController(AppDbContext context) => _context = context;

    [PhanQuyen("Kỹ thuật viên")]
    public IActionResult Index() => RedirectToAction("Index", "LichSuaChua");
}
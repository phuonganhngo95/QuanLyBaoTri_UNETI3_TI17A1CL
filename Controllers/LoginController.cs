// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo controller LoginController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View("Index");
            }

            tenDangNhap = tenDangNhap.Trim();

            // Bước 1: tìm tài khoản theo tên đăng nhập (EF Core + LINQ)
            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
            {
                ViewBag.Error = "Tài khoản không tồn tại.";
                return View("Index");
            }

            // Bước 2: so sánh mật khẩu trong C# (phân biệt hoa/thường)
            if (taiKhoan.MatKhau != matKhau)
            {
                ViewBag.Error = "Sai mật khẩu.";
                return View("Index");
            }

            // Bước 3: tài khoản bị khóa không được đăng nhập
            if (taiKhoan.TrangThai != "Hoạt động")
            {
                ViewBag.Error = "Tài khoản đã bị khóa.";
                return View("Index");
            }

            // Đăng nhập thành công: xóa Session cũ (nếu có) rồi lưu thông tin mới
            HttpContext.Session.Clear();

            HttpContext.Session.SetInt32(
                "MaTaiKhoan",
                taiKhoan.MaTaiKhoan
            );

            HttpContext.Session.SetString(
                "TenDangNhap",
                taiKhoan.TenDangNhap
            );

            HttpContext.Session.SetString(
                "HoTen",
                taiKhoan.HoTen
            );

            HttpContext.Session.SetString(
                "VaiTro",
                taiKhoan.VaiTro
            );

            return taiKhoan.VaiTro is "Admin" or "Điều phối kỹ thuật" or "Kỹ thuật viên"
                ? RedirectToAction("Index", "Dashboard")
                : RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Login");
        }
    }
}
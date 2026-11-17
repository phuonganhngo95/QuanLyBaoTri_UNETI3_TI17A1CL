// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo filter YeuCauDangNhapAttribute.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Filters
{
    public class YeuCauDangNhapAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(
            ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var controller = context.Controller as Controller;

            // Login được phép truy cập khi chưa đăng nhập
            if (controller is Controllers.LoginController)
            {
                await next();
                return;
            }

            var session = context.HttpContext.Session;
            var tenDangNhap = session.GetString("TenDangNhap");
            var maTaiKhoan = session.GetInt32("MaTaiKhoan");

            if (string.IsNullOrEmpty(tenDangNhap) || maTaiKhoan == null)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            // Đối chiếu lại với DB để khóa tài khoản / đổi vai trò có hiệu lực ngay,
            // không phải chờ hết phiên đăng nhập.
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var taiKhoan = await db.TaiKhoan
                .AsNoTracking()
                .Where(t => t.MaTaiKhoan == maTaiKhoan.Value)
                .Select(t => new { t.TenDangNhap, t.HoTen, t.VaiTro, t.TrangThai })
                .FirstOrDefaultAsync();

            if (taiKhoan == null || taiKhoan.TrangThai != "Hoạt động")
            {
                session.Clear();
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            session.SetString("TenDangNhap", taiKhoan.TenDangNhap);
            session.SetString("HoTen", taiKhoan.HoTen);
            session.SetString("VaiTro", taiKhoan.VaiTro);

            await next();
        }
    }
}
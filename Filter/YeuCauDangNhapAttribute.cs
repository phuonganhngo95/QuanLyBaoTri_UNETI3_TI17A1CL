// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo filter YeuCauDangNhapAttribute.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Filters
{
    public class YeuCauDangNhapAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controller = context.Controller as Controller;

            // Login được phép truy cập khi chưa đăng nhập
            if (controller is Controllers.LoginController)
            {
                return;
            }

            var tenDangNhap =
                context.HttpContext.Session.GetString("TenDangNhap");

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Login",
                    null
                );
            }
        }
    }
}
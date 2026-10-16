// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo filter PhanQuyenAttribute.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Filters
{
    public class PhanQuyenAttribute : ActionFilterAttribute
    {
        private readonly string[] _vaiTroChoPhep;

        public PhanQuyenAttribute(params string[] vaiTroChoPhep)
        {
            _vaiTroChoPhep = vaiTroChoPhep;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var vaiTro =
                context.HttpContext.Session.GetString("VaiTro");

            if (string.IsNullOrEmpty(vaiTro))
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Login",
                    null
                );

                return;
            }

            if (!_vaiTroChoPhep.Contains(vaiTro))
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Home",
                    null
                );
            }
        }
    }
}
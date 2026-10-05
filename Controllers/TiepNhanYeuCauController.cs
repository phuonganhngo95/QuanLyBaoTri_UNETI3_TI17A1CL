using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    public class TiepNhanYeuCauController : Controller
    {
        private readonly ITiepNhanYeuCauService _service;

        public TiepNhanYeuCauController(ITiepNhanYeuCauService service)
        {
            _service = service;
        }

        // Kiểm tra phân quyền: Chỉ Admin hoặc Điều phối kỹ thuật mới được xét duyệt
        private bool KiemTraQuyenTruyCap()
        {
            var role = HttpContext.Session.GetString("VaiTro");
            return role == "Admin" || role == "Điều phối kỹ thuật";
        }

        // GET: /TiepNhanYeuCau/Index
        [HttpGet]
        public async Task<IActionResult> Index(DanhSachYeuCauXuLyViewModel filter)
        {
            if (!KiemTraQuyenTruyCap())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào chức năng tiếp nhận yêu cầu.";
                return RedirectToAction("Login", "TaiKhoan");
            }

            var model = await _service.GetDanhSachYeuCauAsync(filter);
            return View(model);
        }

        // GET: /TiepNhanYeuCau/XetDuyet/5
        [HttpGet]
        public async Task<IActionResult> XetDuyet(int id)
        {
            if (!KiemTraQuyenTruyCap())
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var model = await _service.GetThongTinXetDuyetAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            // Chỉ cho phép duyệt những yêu cầu đang ở trạng thái 'Chờ tiếp nhận'
            if (model.TrangThaiHienTai != "Chờ tiếp nhận")
            {
                TempData["ErrorMessage"] = "Chỉ có thể xét duyệt các yêu cầu đang ở trạng thái 'Chờ tiếp nhận'.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // POST: /TiepNhanYeuCau/XetDuyet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XetDuyet(XetDuyetYeuCauViewModel model)
        {
            if (!KiemTraQuyenTruyCap())
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            if (!ModelState.IsValid)
            {
                // Nếu dữ liệu nhập lỗi, lấy lại thông tin thiết bị để giữ hiển thị trên View
                var refModel = await _service.GetThongTinXetDuyetAsync(model.MaYeuCau);
                if (refModel != null)
                {
                    model.HoTenNguoiYeuCau = refModel.HoTenNguoiYeuCau;
                    model.DonViNguoiYeuCau = refModel.DonViNguoiYeuCau;
                    model.TenThietBi = refModel.TenThietBi;
                    model.SoSeri = refModel.SoSeri;
                    model.LoaiYeuCau = refModel.LoaiYeuCau;
                    model.HanBaoHanh = refModel.HanBaoHanh;
                    model.ConBaoHanh = refModel.ConBaoHanh;
                    model.MoTaSuCo = refModel.MoTaSuCo;
                    model.NgayGui = refModel.NgayGui;
                    model.TrangThaiHienTai = refModel.TrangThaiHienTai;
                    model.SoLanSuaThanhCong12Thang = refModel.SoLanSuaThanhCong12Thang;
                    model.CanhBaoThanhLy = refModel.CanhBaoThanhLy;
                }
                return View(model);
            }

            var result = await _service.XuLyTiepNhanAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /TiepNhanYeuCau/TaiCongViec
        [HttpGet]
        public async Task<IActionResult> TaiCongViec()
        {
            if (!KiemTraQuyenTruyCap())
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var report = await _service.GetBaoCaoTaiCongViecAsync();
            return View(report);
        }
    }
}

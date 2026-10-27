// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Tiếp nhận, xét duyệt, trạng thái và kiểm soát tải công việc.
using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;
using QuanLyBaoTri_UNETI3_TI17A1CL.Constants;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    [PhanQuyen(HangSoNghiepVu.VaiTro.DieuPhoi)]
    public class TiepNhanYeuCauController : Controller
    {
        private readonly ITiepNhanYeuCauService _service;

        public TiepNhanYeuCauController(ITiepNhanYeuCauService service)
        {
            _service = service;
        }

        // GET /TiepNhanYeuCau: xử lý bộ lọc và trả về toàn bộ trang MVC.
        [HttpGet]
        public async Task<IActionResult> Index(DanhSachYeuCauXuLyViewModel filter)
        {
            filter.LoiBoLoc = null;
            if (filter.NgayGuiTu.HasValue && filter.NgayGuiDen.HasValue &&
                filter.NgayGuiTu.Value.Date > filter.NgayGuiDen.Value.Date)
            {
                const string loiNgay = "Từ ngày không được sau Đến ngày.";
                ModelState.AddModelError(string.Empty, loiNgay);
                filter.LoiBoLoc = loiNgay;
            }

            var model = await _service.GetDanhSachYeuCauAsync(filter);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            if (id <= 0) return NotFound();

            var model = await _service.GetChiTietAsync(id);
            return model == null ? NotFound() : View(model);
        }

        [HttpGet]
        public async Task<IActionResult> XetDuyet(int id)
        {
            if (id <= 0) return NotFound();

            var model = await _service.GetThongTinXetDuyetAsync(id);
            if (model == null) return NotFound();

            if (!LuongTrangThaiYeuCau.CoTheXetTiepNhan(model.TrangThaiHienTai))
            {
                TempData["ErrorMessage"] = $"Yêu cầu #{id} đang ở trạng thái '{model.TrangThaiHienTai}', không thể xét tiếp nhận.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XetDuyet(XetDuyetYeuCauViewModel model)
        {
            if (!ModelState.IsValid)
                return await HienThiLaiXetDuyetAsync(model);

            var result = await _service.XuLyTiepNhanAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return await HienThiLaiXetDuyetAsync(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(ChiTiet), new { id = model.MaYeuCau });
        }

        [HttpGet]
        public async Task<IActionResult> TaiCongViec()
            => View(await _service.GetTaiKyThuatVienAsync());

        [HttpGet]
        public async Task<IActionResult> ThietBiHongLap()
            => View(await _service.GetThietBiHongLapAsync());

        // 8.5: kiểm tra tải của một kỹ thuật viên (JSON). Dùng ở trang Chi tiết/Tải công việc;
        // Module 5 có thể gọi cùng endpoint này khi lập lịch (xem HuongDanTichHop_Module4.md).
        [HttpGet]
        public async Task<IActionResult> KiemTraTaiKyThuatVien(string? ten)
        {
            var kyThuatVien = (ten ?? string.Empty).Trim();
            if (kyThuatVien.Length > 100) kyThuatVien = kyThuatVien[..100];

            return Json(await _service.KiemTraTaiKyThuatVienAsync(kyThuatVien));
        }

        // Sau lỗi validation, chỉ lấy lại dữ liệu hiển thị từ DB; chỉ giữ hai trường do điều phối nhập.
        private async Task<IActionResult> HienThiLaiXetDuyetAsync(XetDuyetYeuCauViewModel posted)
        {
            if (posted.MaYeuCau <= 0) return NotFound();

            var vm = await _service.GetThongTinXetDuyetAsync(posted.MaYeuCau);
            if (vm == null) return NotFound();

            if (!LuongTrangThaiYeuCau.CoTheXetTiepNhan(vm.TrangThaiHienTai))
            {
                TempData["ErrorMessage"] = "Yêu cầu đã thay đổi trạng thái hoặc đã được xử lý. Vui lòng kiểm tra lại chi tiết.";
                return RedirectToAction(nameof(ChiTiet), new { id = posted.MaYeuCau });
            }

            vm.QuyetDinh = posted.QuyetDinh;
            vm.NhanXetTiepNhan = posted.NhanXetTiepNhan;
            return View("XetDuyet", vm);
        }
    }
}

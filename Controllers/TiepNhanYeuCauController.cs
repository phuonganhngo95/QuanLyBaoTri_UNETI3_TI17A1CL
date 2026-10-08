// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Controller tiếp nhận yêu cầu: danh sách yêu cầu cần xử lý, chi tiết, xét tiếp nhận/từ chối, tải công việc kỹ thuật viên và thiết bị hỏng lặp lại.
using Microsoft.AspNetCore.Mvc;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    /// Quyền được kiểm tra ngay tại Controller bằng [PhanQuyen]: chưa đăng nhập thì chuyển về trang đăng nhập,
    [PhanQuyen(HangSo.VaiTro.DieuPhoi)]
    public class TiepNhanYeuCauController : Controller
    {
        private readonly ITiepNhanYeuCauService _service;

        public TiepNhanYeuCauController(ITiepNhanYeuCauService service)
        {
            _service = service;
        }

        // GET: /TiepNhanYeuCau
        [HttpGet]
        public async Task<IActionResult> Index(DanhSachYeuCauXuLyViewModel filter)
        {
            if (filter.NgayGuiTu.HasValue && filter.NgayGuiDen.HasValue && filter.NgayGuiTu > filter.NgayGuiDen)
                ModelState.AddModelError(string.Empty, "\"Từ ngày\" không được sau \"Đến ngày\".");

            var model = await _service.GetDanhSachYeuCauAsync(filter);
            return View(model);
        }

        // GET: /TiepNhanYeuCau/ChiTiet/5
        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var model = await _service.GetChiTietAsync(id);
            if (model == null) return NotFound();

            return View(model);
        }

        // GET: /TiepNhanYeuCau/XetDuyet/5
        [HttpGet]
        public async Task<IActionResult> XetDuyet(int id)
        {
            var model = await _service.GetThongTinXetDuyetAsync(id);
            if (model == null) return NotFound();

            // Chỉ yêu cầu "Chờ tiếp nhận" mới được xét tiếp nhận/từ chối
            if (!LuongTrangThaiYeuCau.CoTheXetTiepNhan(model.TrangThaiHienTai))
            {
                TempData["ErrorMessage"] = $"Yêu cầu #{id} đang ở trạng thái '{model.TrangThaiHienTai}', không thể xét tiếp nhận.";
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            return View(model);
        }

        // POST: /TiepNhanYeuCau/XetDuyet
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

        // GET: /TiepNhanYeuCau/TaiCongViec  (tải công việc kỹ thuật viên)
        [HttpGet]
        public async Task<IActionResult> TaiCongViec()
        {
            return View(await _service.GetTaiKyThuatVienAsync());
        }

        // GET: /TiepNhanYeuCau/ThietBiHongLap  (thiết bị sửa chữa nhiều lần trong 12 tháng)
        [HttpGet]
        public async Task<IActionResult> ThietBiHongLap()
        {
            return View(await _service.GetThietBiHongLapAsync());
        }

        // Lấy lại thông tin hiển thị từ CSDL (không tin dữ liệu từ form), giữ lại phần người dùng đã nhập
        private async Task<IActionResult> HienThiLaiXetDuyetAsync(XetDuyetYeuCauViewModel posted)
        {
            var vm = await _service.GetThongTinXetDuyetAsync(posted.MaYeuCau);
            if (vm == null) return NotFound();

            vm.QuyetDinh = posted.QuyetDinh;
            vm.NhanXetTiepNhan = posted.NhanXetTiepNhan;
            return View(vm);
        }
    }
}

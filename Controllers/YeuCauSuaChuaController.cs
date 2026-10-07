// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: Module 3 _ Gửi, hủy, theo dõi yêu cầu sửa chữa và kiểm soát quyền dữ liệu

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    public class YeuCauSuaChuaController : Controller
    {
        private readonly AppDbContext _context;

        private static readonly string[] TrangThaiKetThuc =
        {
            "Hoàn thành",
            "Không sửa được",
            "Từ chối",
            "Đã hủy"
        };

        private static readonly string[] LoaiYeuCauHopLe =
        {
            "Bảo hành",
            "Sửa chữa",
            "Bảo trì định kỳ"
        };

        private static readonly string[] MucDoUuTienHopLe =
        {
            "Thấp",
            "Trung bình",
            "Cao",
            "Khẩn cấp"
        };

        public YeuCauSuaChuaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var query = _context.YeuCauSuaChua
                .AsNoTracking()
                .Include(x => x.NguoiYeuCau)
                .Include(x => x.ThietBi)
                .Include(x => x.LichSuaChuas)
                .Include(x => x.KetQuaSuaChua)
                .AsQueryable();

            if (!LaQuanTriHoacDieuPhoi())
            {
                query = query.Where(x =>
                    x.NguoiYeuCau.MaTaiKhoan == maTaiKhoan.Value);
            }

            var danhSach = await query
                .OrderByDescending(x => x.NgayGui)
                .ToListAsync();

            return View(danhSach);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await LayNguoiYeuCauDangNhap();

            if (nguoiYeuCau == null)
            {
                TempData["Loi"] = "Bạn cần khai báo hồ sơ cá nhân trước khi gửi yêu cầu sửa chữa.";
                return RedirectToAction("TaoHoSo", "NguoiYeuCau");
            }

            if (!string.Equals(nguoiYeuCau.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Loi"] = "Hồ sơ người yêu cầu đang không hoạt động.";
                return RedirectToAction(nameof(Index));
            }

            await NapDanhSachThietBi(nguoiYeuCau);

            return View(new YeuCauSuaChua());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien")] YeuCauSuaChua model)
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await LayNguoiYeuCauDangNhap();

            if (nguoiYeuCau == null)
            {
                TempData["Loi"] = "Bạn cần khai báo hồ sơ cá nhân trước khi gửi yêu cầu sửa chữa.";
                return RedirectToAction("TaoHoSo", "NguoiYeuCau");
            }

            if (!string.Equals(nguoiYeuCau.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty,
                    "Người yêu cầu đang không hoạt động.");
            }

            if (string.IsNullOrWhiteSpace(nguoiYeuCau.HoTen) ||
                string.IsNullOrWhiteSpace(nguoiYeuCau.DonVi))
            {
                ModelState.AddModelError(string.Empty,
                    "Hồ sơ cá nhân chưa khai báo đầy đủ họ tên và đơn vị.");
            }

            if (!LoaiYeuCauHopLe.Contains(model.LoaiYeuCau))
            {
                ModelState.AddModelError(nameof(model.LoaiYeuCau),
                    "Loại yêu cầu không hợp lệ.");
            }

            if (!MucDoUuTienHopLe.Contains(model.MucDoUuTien))
            {
                ModelState.AddModelError(nameof(model.MucDoUuTien),
                    "Mức độ ưu tiên không hợp lệ.");
            }

            var thietBi = await _context.ThietBi
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaThietBi == model.MaThietBi);

            if (thietBi == null)
            {
                ModelState.AddModelError(nameof(model.MaThietBi),
                    "Thiết bị không tồn tại.");
            }
            else
            {
                if (!string.Equals(
                        thietBi.DonViQuanLy?.Trim(),
                        nguoiYeuCau.DonVi?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.MaThietBi),
                        "Bạn chỉ được gửi yêu cầu cho thiết bị thuộc đơn vị của mình.");
                }

                if (!string.Equals(
                        thietBi.TrangThai,
                        "Đang sử dụng",
                        StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.MaThietBi),
                        "Chỉ thiết bị đang ở trạng thái Đang sử dụng mới được gửi yêu cầu.");
                }

                if (model.LoaiYeuCau == "Bảo hành")
                {
                    if (!thietBi.HanBaoHanh.HasValue ||
                        thietBi.HanBaoHanh.Value.Date < DateTime.Today)
                    {
                        ModelState.AddModelError(nameof(model.LoaiYeuCau),
                            "Thiết bị đã hết hạn bảo hành nên không thể gửi yêu cầu Bảo hành.");
                    }
                }

                var coYeuCauDangXuLy = await _context.YeuCauSuaChua
                    .AnyAsync(x =>
                        x.MaThietBi == thietBi.MaThietBi &&
                        !TrangThaiKetThuc.Contains(x.TrangThai));

                if (coYeuCauDangXuLy)
                {
                    ModelState.AddModelError(nameof(model.MaThietBi),
                        "Thiết bị đang có một yêu cầu sửa chữa khác chưa kết thúc.");
                }
            }

            if (string.IsNullOrWhiteSpace(model.MoTaSuCo) ||
                model.MoTaSuCo.Trim().Length < 10)
            {
                ModelState.AddModelError(nameof(model.MoTaSuCo),
                    "Mô tả sự cố phải có ít nhất 10 ký tự.");
            }

            if (!ModelState.IsValid)
            {
                await NapDanhSachThietBi(nguoiYeuCau, model.MaThietBi);
                return View(model);
            }

            var yeuCau = new YeuCauSuaChua
            {
                MaNguoiYeuCau = nguoiYeuCau.MaNguoiYeuCau,
                MaThietBi = model.MaThietBi,
                LoaiYeuCau = model.LoaiYeuCau.Trim(),
                MoTaSuCo = model.MoTaSuCo.Trim(),
                MucDoUuTien = model.MucDoUuTien.Trim(),
                NgayGui = DateTime.Now,
                TrangThai = "Chờ tiếp nhận",
                NgayXuLy = null,
                NhanXetTiepNhan = null
            };

            _context.YeuCauSuaChua.Add(yeuCau);
            await _context.SaveChangesAsync();

            TempData["ThongBao"] =
                $"Gửi yêu cầu sửa chữa #{yeuCau.MaYeuCau} thành công.";

            return RedirectToAction(nameof(Details),
                new { id = yeuCau.MaYeuCau });
        }

        public async Task<IActionResult> Details(int id)
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var yeuCau = await _context.YeuCauSuaChua
                .AsNoTracking()
                .Include(x => x.NguoiYeuCau)
                .Include(x => x.ThietBi)
                    .ThenInclude(x => x.LoaiThietBi)
                .Include(x => x.LichSuaChuas)
                .Include(x => x.KetQuaSuaChua)
                .FirstOrDefaultAsync(x => x.MaYeuCau == id);

            if (yeuCau == null)
                return NotFound();

            if (!LaQuanTriHoacDieuPhoi() &&
                yeuCau.NguoiYeuCau.MaTaiKhoan != maTaiKhoan.Value)
            {
                return Forbid();
            }

            return View(yeuCau);
        }

        public IActionResult TheoDoi(int id)
        {
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Huy(int id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            var yeuCau = await LayYeuCauCuaNguoiDangNhap(id, theoDoi: false);

            if (yeuCau == null)
                return NotFound();

            if (!CoTheHuy(yeuCau))
            {
                TempData["Loi"] =
                    "Yêu cầu ở trạng thái hiện tại không được phép hủy.";

                return RedirectToAction(nameof(Details), new { id });
            }

            return View(yeuCau);
        }

        [HttpPost, ActionName("Huy")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyConfirmed(int id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            var yeuCau = await LayYeuCauCuaNguoiDangNhap(id, theoDoi: true);

            if (yeuCau == null)
                return NotFound();

            if (!CoTheHuy(yeuCau))
            {
                TempData["Loi"] =
                    "Yêu cầu đã thay đổi trạng thái và hiện không thể hủy.";

                return RedirectToAction(nameof(Details), new { id });
            }

            yeuCau.TrangThai = "Đã hủy";
            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Đã hủy yêu cầu sửa chữa.";
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task<NguoiYeuCau?> LayNguoiYeuCauDangNhap()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return null;

            return await _context.NguoiYeuCau
                .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);
        }

        private async Task<YeuCauSuaChua?> LayYeuCauCuaNguoiDangNhap(
            int id,
            bool theoDoi)
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return null;

            IQueryable<YeuCauSuaChua> query = _context.YeuCauSuaChua
                .Include(x => x.NguoiYeuCau)
                .Include(x => x.ThietBi)
                .Include(x => x.LichSuaChuas);

            if (!theoDoi)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(x =>
                x.MaYeuCau == id &&
                x.NguoiYeuCau.MaTaiKhoan == maTaiKhoan.Value);
        }

        private bool CoTheHuy(YeuCauSuaChua yeuCau)
        {
            if (yeuCau.TrangThai == "Chờ tiếp nhận")
                return true;

            if (yeuCau.TrangThai == "Đã tiếp nhận")
            {
                var coLichDangHieuLuc = yeuCau.LichSuaChuas
                    .Any(x => x.TrangThai != "Đã hủy");

                return !coLichDangHieuLuc;
            }

            return false;
        }

        private async Task NapDanhSachThietBi(
            NguoiYeuCau nguoiYeuCau,
            int? maThietBiDangChon = null)
        {
            var thietBis = await _context.ThietBi
                .AsNoTracking()
                .Where(x =>
                    x.DonViQuanLy == nguoiYeuCau.DonVi &&
                    x.TrangThai == "Đang sử dụng")
                .Where(x => !_context.YeuCauSuaChua.Any(y =>
                    y.MaThietBi == x.MaThietBi &&
                    !TrangThaiKetThuc.Contains(y.TrangThai)))
                .OrderBy(x => x.TenThietBi)
                .Select(x => new
                {
                    x.MaThietBi,
                    TenHienThi = x.TenThietBi +
                                 " - Seri: " + x.SoSeri +
                                 (x.HanBaoHanh.HasValue &&
                                  x.HanBaoHanh.Value.Date >= DateTime.Today
                                     ? " - Còn bảo hành"
                                     : " - Hết bảo hành")
                })
                .ToListAsync();

            ViewBag.MaThietBi = new SelectList(
                thietBis,
                "MaThietBi",
                "TenHienThi",
                maThietBiDangChon);
        }

        private int? MaTaiKhoanDangNhap()
        {
            return HttpContext.Session.GetInt32("MaTaiKhoan");
        }

        private bool DaDangNhap()
        {
            return MaTaiKhoanDangNhap().HasValue;
        }

        private bool LaQuanTriHoacDieuPhoi()
        {
            var vaiTro = HttpContext.Session.GetString("VaiTro");

            return vaiTro == "Admin" ||
                   vaiTro == "Điều phối kỹ thuật";
        }

        private IActionResult ChuyenDenDangNhap()
        {
            TempData["Loi"] = "Vui lòng đăng nhập để sử dụng chức năng này.";
            return RedirectToAction("Index", "Login");
        }
    }
}

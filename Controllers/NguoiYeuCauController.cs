// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: Module 3 _ Quản lý người yêu cầu và hồ sơ cá nhân

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Controllers
{
    public class NguoiYeuCauController : Controller
    {
        private readonly AppDbContext _context;

        public NguoiYeuCauController(AppDbContext context)
        {
            _context = context;
        }

        [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
        public async Task<IActionResult> Index(string? hoTen, string? donVi, string? chucVu, string? lienHe, string? trangThai, string? tuKhoa, int trang = 1)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            if (!LaQuanTriHoacDieuPhoi())
                return RedirectToAction(nameof(HoSoCuaToi));

            const int kichThuocTrang = 10;

            if (trang < 1)
                trang = 1;

            var truyVan = _context.NguoiYeuCau
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .AsQueryable();

            // Giữ tương thích liên kết tìm kiếm cũ.
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                truyVan = truyVan.Where(x =>
                    x.HoTen.Contains(tuKhoa) ||
                    x.DonVi.Contains(tuKhoa) ||
                    (x.ChucVu != null && x.ChucVu.Contains(tuKhoa)) ||
                    (x.SoDienThoai != null && x.SoDienThoai.Contains(tuKhoa)) ||
                    (x.Email != null && x.Email.Contains(tuKhoa)) ||
                    x.MaNguoiYeuCau.ToString() == tuKhoa);
            }
            hoTen = hoTen?.Trim(); donVi = donVi?.Trim(); chucVu = chucVu?.Trim(); lienHe = lienHe?.Trim();
            if (!string.IsNullOrWhiteSpace(hoTen)) truyVan = truyVan.Where(x => x.HoTen.Contains(hoTen));
            if (!string.IsNullOrWhiteSpace(donVi)) truyVan = truyVan.Where(x => x.DonVi.Contains(donVi));
            if (!string.IsNullOrWhiteSpace(chucVu)) truyVan = truyVan.Where(x => x.ChucVu != null && x.ChucVu.Contains(chucVu));
            if (!string.IsNullOrWhiteSpace(lienHe)) truyVan = truyVan.Where(x => (x.SoDienThoai != null && x.SoDienThoai.Contains(lienHe)) || (x.Email != null && x.Email.Contains(lienHe)));
            if (!string.IsNullOrWhiteSpace(trangThai)) truyVan = truyVan.Where(x => x.TrangThai == trangThai);

            int tongSoBanGhi = await truyVan.CountAsync();

            int tongSoTrang = (int)Math.Ceiling(
                tongSoBanGhi / (double)kichThuocTrang);

            if (tongSoTrang > 0 && trang > tongSoTrang)
                trang = tongSoTrang;

            var danhSach = await truyVan
                .OrderBy(x => x.HoTen)
                .Skip((trang - 1) * kichThuocTrang)
                .Take(kichThuocTrang)
                .ToListAsync();

            ViewBag.HoTen = hoTen; ViewBag.DonVi = donVi; ViewBag.ChucVu = chucVu; ViewBag.LienHe = lienHe; ViewBag.TrangThaiLoc = trangThai; ViewBag.TuKhoa = tuKhoa;
            ViewBag.DanhSachDonVi = await _context.NguoiYeuCau.AsNoTracking().Where(x => x.DonVi != null && x.DonVi != "").Select(x => x.DonVi).Distinct().OrderBy(x => x).ToListAsync();
            ViewBag.DanhSachChucVu = await _context.NguoiYeuCau.AsNoTracking().Where(x => x.ChucVu != null && x.ChucVu != "").Select(x => x.ChucVu!).Distinct().OrderBy(x => x).ToListAsync();
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.TongSoBanGhi = tongSoBanGhi;

            return View(danhSach);
        }

        [PhanQuyen("Admin", "Điều phối kỹ thuật", "Người dùng")]
        public async Task<IActionResult> Details(int id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.MaNguoiYeuCau == id);

            if (nguoiYeuCau == null)
                return NotFound();

            var maTaiKhoan = MaTaiKhoanDangNhap();

            if (!LaQuanTriHoacDieuPhoi() &&
                nguoiYeuCau.MaTaiKhoan != maTaiKhoan)
            {
                return StatusCode(403);
            }

            return View(nguoiYeuCau);
        }

        [HttpGet]
        [PhanQuyen("Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return StatusCode(403);

            if (id == null)
                return NotFound();

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaNguoiYeuCau == id.Value);

            if (nguoiYeuCau == null)
                return NotFound();

            return View(nguoiYeuCau);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [PhanQuyen("Admin")]
        public async Task<IActionResult> Edit(
    int id,
    [Bind("HoTen,DonVi,ChucVu,SoDienThoai,Email,ViTriLamViec,TrangThai")]
    NguoiYeuCau model)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return StatusCode(403);

            var nguoiYeuCau = await _context.NguoiYeuCau
                .FirstOrDefaultAsync(x => x.MaNguoiYeuCau == id);

            if (nguoiYeuCau == null)
                return NotFound();

            ModelState.Remove(nameof(NguoiYeuCau.TaiKhoan));

            if (!ModelState.IsValid)
            {
                model.MaNguoiYeuCau = id;
                model.MaTaiKhoan = nguoiYeuCau.MaTaiKhoan;
                return View(model);
            }

            nguoiYeuCau.HoTen = model.HoTen.Trim();
            nguoiYeuCau.DonVi = model.DonVi.Trim();
            nguoiYeuCau.ChucVu = model.ChucVu?.Trim();
            nguoiYeuCau.SoDienThoai = model.SoDienThoai?.Trim();
            nguoiYeuCau.Email = model.Email?.Trim();
            nguoiYeuCau.ViTriLamViec = model.ViTriLamViec?.Trim();
            nguoiYeuCau.TrangThai = model.TrangThai;

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Cập nhật người yêu cầu thành công.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [PhanQuyen("Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return StatusCode(403);

            if (id == null)
                return NotFound();

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.MaNguoiYeuCau == id.Value);

            if (nguoiYeuCau == null)
                return NotFound();

            return View(nguoiYeuCau);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [PhanQuyen("Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap();

            if (HttpContext.Session.GetString("VaiTro") != "Admin")
                return StatusCode(403);

            var nguoiYeuCau = await _context.NguoiYeuCau
                .FirstOrDefaultAsync(x => x.MaNguoiYeuCau == id);

            if (nguoiYeuCau == null)
                return NotFound();

            bool coYeuCauSuaChua = await _context.YeuCauSuaChua
                .AnyAsync(x => x.MaNguoiYeuCau == id);

            if (coYeuCauSuaChua)
            {
                TempData["Loi"] =
                    "Không thể xóa người yêu cầu vì đã có yêu cầu sửa chữa liên quan.";

                return RedirectToAction(nameof(Index));
            }

            _context.NguoiYeuCau.Remove(nguoiYeuCau);

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Xóa người yêu cầu thành công.";

            return RedirectToAction(nameof(Index));
        }
        [PhanQuyen("Người dùng")]
        public async Task<IActionResult> HoSoCuaToi()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (nguoiYeuCau == null)
            {
                TempData["ThongBao"] = "Bạn chưa có hồ sơ người yêu cầu. Hãy khai báo hồ sơ trước.";
                return RedirectToAction(nameof(TaoHoSo));
            }

            return View(nguoiYeuCau);
        }

        [HttpGet]
        [PhanQuyen("Người dùng")]
        public async Task<IActionResult> TaoHoSo()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var daCoHoSo = await _context.NguoiYeuCau
                .AnyAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (daCoHoSo)
                return RedirectToAction(nameof(HoSoCuaToi));

            var taiKhoan = await _context.TaiKhoan
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (taiKhoan == null)
            {
                HttpContext.Session.Clear();
                return ChuyenDenDangNhap();
            }

            var model = new NguoiYeuCau
            {
                HoTen = taiKhoan.HoTen,
                Email = taiKhoan.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [PhanQuyen("Người dùng")]
        public async Task<IActionResult> TaoHoSo(
            [Bind("HoTen,DonVi,ChucVu,SoDienThoai,Email,ViTriLamViec")] NguoiYeuCau model)
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var daCoHoSo = await _context.NguoiYeuCau
                .AnyAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (daCoHoSo)
            {
                TempData["Loi"] = "Tài khoản này đã có hồ sơ người yêu cầu.";
                return RedirectToAction(nameof(HoSoCuaToi));
            }

            // MaTaiKhoan is assigned from the authenticated session and TaiKhoan
            // is an EF navigation property; neither is posted by the form.
            ModelState.Remove(nameof(NguoiYeuCau.TaiKhoan));
            ModelState.Remove(nameof(NguoiYeuCau.MaTaiKhoan));
            if (!ModelState.IsValid)
                return View(model);

            model.MaTaiKhoan = maTaiKhoan.Value;
            model.TrangThai = "Hoạt động";

            model.HoTen = model.HoTen.Trim();
            model.DonVi = model.DonVi.Trim();
            model.ChucVu = model.ChucVu?.Trim();
            model.SoDienThoai = model.SoDienThoai?.Trim();
            model.Email = model.Email?.Trim();
            model.ViTriLamViec = model.ViTriLamViec?.Trim();

            _context.NguoiYeuCau.Add(model);
            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Tạo hồ sơ cá nhân thành công.";
            return RedirectToAction(nameof(HoSoCuaToi));
        }

        [HttpGet]
        [PhanQuyen("Người dùng")]
        public async Task<IActionResult> ChinhSuaHoSo()
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();
            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await _context.NguoiYeuCau
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (nguoiYeuCau == null)
                return RedirectToAction(nameof(TaoHoSo));

            return View(nguoiYeuCau);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [PhanQuyen("Người dùng")]
        public async Task<IActionResult> ChinhSuaHoSo(
            [Bind("HoTen,DonVi,ChucVu,SoDienThoai,Email,ViTriLamViec")] NguoiYeuCau model)
        {
            var maTaiKhoan = MaTaiKhoanDangNhap();

            if (maTaiKhoan == null)
                return ChuyenDenDangNhap();

            var nguoiYeuCau = await _context.NguoiYeuCau
            .Include(x => x.TaiKhoan)
            .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);

            if (nguoiYeuCau == null)
                return NotFound();

            ModelState.Remove(nameof(NguoiYeuCau.TaiKhoan));
            // Đơn vị quyết định phạm vi thiết bị được xem/gửi yêu cầu nên người dùng không tự đổi;
            // cần đổi đơn vị thì nhờ Admin sửa hồ sơ.
            ModelState.Remove(nameof(NguoiYeuCau.DonVi));
            model.DonVi = nguoiYeuCau.DonVi;
            // Nếu dữ liệu không hợp lệ, hiển thị lại lỗi trên biểu mẫu.
            if (!ModelState.IsValid)
            {
                model.MaNguoiYeuCau = nguoiYeuCau.MaNguoiYeuCau;
                model.MaTaiKhoan = nguoiYeuCau.MaTaiKhoan;
                model.TrangThai = nguoiYeuCau.TrangThai;

                return View(model);
            }

            // Cập nhật hồ sơ đang thuộc tài khoản đăng nhập.
            nguoiYeuCau.HoTen = model.HoTen?.Trim() ?? "";
            nguoiYeuCau.ChucVu = model.ChucVu?.Trim();
            nguoiYeuCau.SoDienThoai = model.SoDienThoai?.Trim();
            // Email tài khoản là nguồn chuẩn, đồng bộ sang hồ sơ.
            var emailMoi = model.Email?.Trim();
            if (!string.IsNullOrEmpty(emailMoi))
            {
                nguoiYeuCau.TaiKhoan.Email = emailMoi;
            }
            nguoiYeuCau.Email = emailMoi;
            nguoiYeuCau.ViTriLamViec = model.ViTriLamViec?.Trim();

            try
            {
                await _context.SaveChangesAsync();

                TempData["ThongBao"] = "Cập nhật hồ sơ cá nhân thành công.";
                return RedirectToAction(nameof(HoSoCuaToi));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể lưu hồ sơ vào cơ sở dữ liệu. Vui lòng kiểm tra dữ liệu và thử lại.");

                model.MaNguoiYeuCau = nguoiYeuCau.MaNguoiYeuCau;
                model.MaTaiKhoan = nguoiYeuCau.MaTaiKhoan;
                model.TrangThai = nguoiYeuCau.TrangThai;

                return View(model);
            }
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

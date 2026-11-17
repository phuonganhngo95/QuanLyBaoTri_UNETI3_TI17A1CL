// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Danh sách yêu cầu (tìm kiếm, lọc, sắp xếp, phân trang), chi tiết, kiểm tra điều kiện
// tiếp nhận, xét tiếp nhận/từ chối, kiểm soát tải kỹ thuật viên và thiết bị hỏng lặp lại
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;
using QuanLyBaoTri_UNETI3_TI17A1CL.Constants;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    public class TiepNhanYeuCauService : ITiepNhanYeuCauService
    {
        private readonly ITiepNhanYeuCauRepository _repository;

        // Mức ưu tiên
        private static readonly Expression<Func<YeuCauSuaChua, int>> ThuHangUuTien =
            y => y.MucDoUuTien == HangSoNghiepVu.MucUuTien.KhanCap ? 4
               : y.MucDoUuTien == HangSoNghiepVu.MucUuTien.Cao ? 3
               : y.MucDoUuTien == HangSoNghiepVu.MucUuTien.TrungBinh ? 2 : 1;

        public TiepNhanYeuCauService(ITiepNhanYeuCauRepository repository)
        {
            _repository = repository;
        }

        private static DateTime MocBaoCao12Thang()
            => DateTime.Now.AddMonths(-HangSoNghiepVu.QuyDinh.SoThangXetHongLap);

        // Yêu cầu do Admin tạo hộ không có hồ sơ người yêu cầu (NguoiYeuCau == null) -> hiển thị người tạo.
        private static string TenNguoiGui(YeuCauSuaChua y)
            => y.NguoiYeuCau?.HoTen
               ?? (y.TaiKhoanTao != null ? $"{y.TaiKhoanTao.HoTen} (Admin tạo hộ)" : "Không rõ");

        private static bool ConBaoHanh(DateTime? hanBaoHanh)
            => hanBaoHanh.HasValue && hanBaoHanh.Value.Date >= DateTime.Today;   // hết hạn sau hết ngày HanBaoHanh

        // 8.1: tìm kiếm -> lọc -> sắp xếp -> phân trang
        public async Task<DanhSachYeuCauXuLyViewModel> GetDanhSachYeuCauAsync(DanhSachYeuCauXuLyViewModel filter, bool includeDanhSachLoaiThietBi = true)
        {
            filter.SortOrder = filter.SortOrder switch
            {
                DanhSachYeuCauXuLyViewModel.SapXepNgayMoi => DanhSachYeuCauXuLyViewModel.SapXepNgayMoi,
                DanhSachYeuCauXuLyViewModel.SapXepNgayCu => DanhSachYeuCauXuLyViewModel.SapXepNgayCu,
                DanhSachYeuCauXuLyViewModel.SapXepUuTienGiam => DanhSachYeuCauXuLyViewModel.SapXepUuTienGiam,
                DanhSachYeuCauXuLyViewModel.SapXepUuTienTang => DanhSachYeuCauXuLyViewModel.SapXepUuTienTang,
                _ => DanhSachYeuCauXuLyViewModel.SapXepNgayMoi
            };

            var query = _repository.GetQueryableYeuCau();

            // 1. Tìm kiếm
            if (!string.IsNullOrWhiteSpace(filter.TenNguoiYeuCau))
            {
                var tuKhoa = filter.TenNguoiYeuCau.Trim();
                query = query.Where(y => (y.NguoiYeuCau != null && y.NguoiYeuCau.HoTen.Contains(tuKhoa))
                                      || (y.NguoiYeuCau == null && y.TaiKhoanTao != null && y.TaiKhoanTao.HoTen.Contains(tuKhoa)));
            }
            if (!string.IsNullOrWhiteSpace(filter.TenThietBi))
            {
                var tuKhoa = filter.TenThietBi.Trim();
                query = query.Where(y => y.ThietBi.TenThietBi.Contains(tuKhoa));
            }

            // 2. Lọc 
            if (filter.MaLoaiThietBi.HasValue && filter.MaLoaiThietBi.Value > 0)
                query = query.Where(y => y.ThietBi.MaLoaiThietBi == filter.MaLoaiThietBi.Value);

            if (!string.IsNullOrWhiteSpace(filter.TrangThai))
                query = query.Where(y => y.TrangThai == filter.TrangThai);

            if (!string.IsNullOrWhiteSpace(filter.MucDoUuTien))
                query = query.Where(y => y.MucDoUuTien == filter.MucDoUuTien);

            if (filter.NgayGuiTu.HasValue)
            {
                var tu = filter.NgayGuiTu.Value.Date;
                query = query.Where(y => y.NgayGui >= tu);
            }
            if (filter.NgayGuiDen.HasValue)
            {
                var den = filter.NgayGuiDen.Value.Date.AddDays(1);   // gồm cả trọn ngày "đến ngày"
                query = query.Where(y => y.NgayGui < den);
            }

            // 3. Sắp xếp 
            query = filter.SortOrder switch
            {
                DanhSachYeuCauXuLyViewModel.SapXepNgayCu
                    => query.OrderBy(y => y.NgayGui).ThenBy(y => y.MaYeuCau),
                DanhSachYeuCauXuLyViewModel.SapXepUuTienGiam
                    => query.OrderByDescending(ThuHangUuTien).ThenBy(y => y.NgayGui).ThenBy(y => y.MaYeuCau),
                DanhSachYeuCauXuLyViewModel.SapXepUuTienTang
                    => query.OrderBy(ThuHangUuTien).ThenBy(y => y.NgayGui).ThenBy(y => y.MaYeuCau),
                _ => query.OrderByDescending(y => y.NgayGui).ThenByDescending(y => y.MaYeuCau)
            };

            // 4. Phân trang
            filter.PageSize = HangSoNghiepVu.QuyDinh.KichThuocTrang;
            filter.TotalItems = await query.CountAsync();
            filter.PageIndex = Math.Clamp(filter.PageIndex, 1, filter.TotalPages);

            var pagedData = await query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            // Đếm số lần sửa của các thiết bị
            var soLanTheoThietBi = await _repository.CountSoLanSuaThanhCongTheoThietBiAsync(
                pagedData.Select(y => y.MaThietBi), MocBaoCao12Thang());

            filter.DanhSachYeuCau = pagedData.Select(item => new YeuCauSuaChuaItemViewModel
            {
                MaYeuCau = item.MaYeuCau,
                HoTenNguoiYeuCau = TenNguoiGui(item),
                TenThietBi = item.ThietBi.TenThietBi,
                TenLoaiThietBi = item.ThietBi.LoaiThietBi?.TenLoaiThietBi ?? string.Empty,
                LoaiYeuCau = item.LoaiYeuCau,
                MucDoUuTien = item.MucDoUuTien,
                NgayGui = item.NgayGui,
                TrangThai = item.TrangThai,
                IsBaoHanhHopLe = item.LoaiYeuCau != HangSoNghiepVu.LoaiYeuCau.BaoHanh || ConBaoHanh(item.ThietBi.HanBaoHanh),
                SoLanSuaTrong12Thang = soLanTheoThietBi.TryGetValue(item.MaThietBi, out var n) ? n : 0
            }).ToList();

            filter.DanhSachLoaiThietBi = includeDanhSachLoaiThietBi
                ? await _repository.GetDanhSachLoaiThietBiAsync()
                : new List<LoaiThietBi>();

            // Thống kê nhanh toàn bộ yêu cầu (không phụ thuộc bộ lọc đang chọn)
            if (includeDanhSachLoaiThietBi)
            {
                var theoTrangThai = await _repository.DemYeuCauTheoTrangThaiAsync();
                filter.ThongKe = new ThongKeNhanhYeuCau
                {
                    TongSo = theoTrangThai.Values.Sum(),
                    ChoTiepNhan = theoTrangThai.GetValueOrDefault(HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan),
                    ChoSuaChua = theoTrangThai.GetValueOrDefault(HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua),
                    KhanCapDangXuLy = await _repository.DemKhanCapDangXuLyAsync()
                };
            }
            return filter;
        }

        // 8.1:Xem chi tiết
        // 8.2: thông tin thiết bị, sự cố, bảo hành, lịch sử, lịch, kết quả
        public async Task<ChiTietYeuCauViewModel?> GetChiTietAsync(int maYeuCau)
        {
            var yc = await _repository.GetChiTietAsync(maYeuCau);
            if (yc == null) return null;

            var tb = yc.ThietBi;
            bool conBh = ConBaoHanh(tb.HanBaoHanh);
            bool coLichHieuLuc = yc.LichSuaChuas.Any(l => l.TrangThai != HangSoNghiepVu.TrangThaiLich.DaHuy);

            var vm = new ChiTietYeuCauViewModel
            {
                MaYeuCau = yc.MaYeuCau,
                LoaiYeuCau = yc.LoaiYeuCau,
                MoTaSuCo = yc.MoTaSuCo,
                MucDoUuTien = yc.MucDoUuTien,
                NgayGui = yc.NgayGui,
                TrangThai = yc.TrangThai,
                NgayXuLy = yc.NgayXuLy,
                NhanXetTiepNhan = yc.NhanXetTiepNhan,

                HoTenNguoiYeuCau = TenNguoiGui(yc),
                DonVi = yc.NguoiYeuCau?.DonVi ?? "Quản trị hệ thống (không có hồ sơ người yêu cầu)",
                ChucVu = yc.NguoiYeuCau?.ChucVu,
                SoDienThoai = yc.NguoiYeuCau?.SoDienThoai,
                Email = yc.NguoiYeuCau?.Email ?? yc.TaiKhoanTao?.Email,
                TrangThaiNguoiYeuCau = yc.NguoiYeuCau?.TrangThai ?? yc.TaiKhoanTao?.TrangThai ?? string.Empty,

                MaThietBi = tb.MaThietBi,
                TenThietBi = tb.TenThietBi,
                SoSeri = tb.SoSeri,
                TenLoaiThietBi = tb.LoaiThietBi?.TenLoaiThietBi ?? string.Empty,
                NhaSanXuat = tb.NhaSanXuat,
                DonViQuanLy = tb.DonViQuanLy,
                ViTriLapDat = tb.ViTriLapDat,
                NgayMua = tb.NgayMua,
                HanBaoHanh = tb.HanBaoHanh,
                TrangThaiThietBi = tb.TrangThai,
                ConBaoHanh = conBh,
                SoNgayBaoHanhConLai = tb.HanBaoHanh.HasValue ? (int?)(tb.HanBaoHanh.Value.Date - DateTime.Today).Days : null,

                CacLich = yc.LichSuaChuas
                    .OrderByDescending(l => l.ThoiGianBatDau)
                    .Select(l => new LichSuaChuaItem
                    {
                        MaLich = l.MaLich,
                        ThoiGianBatDau = l.ThoiGianBatDau,
                        ThoiGianKetThuc = l.ThoiGianKetThuc,
                        KyThuatVien = l.KyThuatVien!.HoTen,
                        DiaDiem = l.DiaDiem,
                        TrangThai = l.TrangThai
                    }).ToList(),

                KetQua = yc.KetQuaSuaChua == null ? null : new KetQuaSuaChuaItem
                {
                    KetQua = yc.KetQuaSuaChua.KetQua,
                    NguyenNhan = yc.KetQuaSuaChua.NguyenNhan,
                    CachKhacPhuc = yc.KetQuaSuaChua.CachKhacPhuc,
                    ChiPhiLinhKien = yc.KetQuaSuaChua.ChiPhiLinhKien,
                    ChiPhiNhanCong = yc.KetQuaSuaChua.ChiPhiNhanCong,
                    NgayCapNhat = yc.KetQuaSuaChua.NgayCapNhat
                },

                LichSuThietBi = await _repository.GetLichSuThietBiAsync(yc.MaThietBi, yc.MaYeuCau, 10),
                CanhBaoHongLap = await KiemTraThietBiHongLapAsync(yc.MaThietBi),

                TrangThaiKeTiep = LuongTrangThaiYeuCau.TrangThaiKeTiep(yc.TrangThai),
                CoTheXetDuyet = LuongTrangThaiYeuCau.CoTheXetTiepNhan(yc.TrangThai),
                CoTheLapLich = LuongTrangThaiYeuCau.CoTheLapLich(yc.TrangThai) && !coLichHieuLuc,
                CoTheNhapKetQua = LuongTrangThaiYeuCau.CoTheNhapKetQua(yc.TrangThai) && yc.KetQuaSuaChua == null
            };

            // 8.5: yêu cầu sắp được lập lịch -> hiển thị tải của từng kỹ thuật viên để điều phối cân nhắc
            if (vm.CoTheLapLich)
                vm.TaiKyThuatVien = await GetTaiKyThuatVienAsync();

            return vm;
        }

        public async Task<XetDuyetYeuCauViewModel?> GetThongTinXetDuyetAsync(int maYeuCau)
        {
            var yc = await _repository.GetByIdWithDetailsAsync(maYeuCau);
            if (yc == null) return null;

            int soLan = await _repository.CountSoLanSuaThanhCongAsync(yc.MaThietBi, MocBaoCao12Thang());

            return new XetDuyetYeuCauViewModel
            {
                MaYeuCau = yc.MaYeuCau,
                HoTenNguoiYeuCau = TenNguoiGui(yc),
                DonViNguoiYeuCau = yc.NguoiYeuCau?.DonVi ?? "Quản trị hệ thống (không có hồ sơ người yêu cầu)",
                TenThietBi = yc.ThietBi.TenThietBi,
                SoSeri = yc.ThietBi.SoSeri,
                TrangThaiThietBi = yc.ThietBi.TrangThai,
                HanBaoHanh = yc.ThietBi.HanBaoHanh,
                ConBaoHanh = ConBaoHanh(yc.ThietBi.HanBaoHanh),
                SoNgayBaoHanhConLai = yc.ThietBi.HanBaoHanh.HasValue
                    ? (int?)(yc.ThietBi.HanBaoHanh.Value.Date - DateTime.Today).Days : null,
                LoaiYeuCau = yc.LoaiYeuCau,
                MucDoUuTien = yc.MucDoUuTien,
                MoTaSuCo = yc.MoTaSuCo,
                NgayGui = yc.NgayGui,
                TrangThaiHienTai = yc.TrangThai,
                SoLanSuaThanhCong12Thang = soLan,
                CanhBaoThanhLy = soLan >= HangSoNghiepVu.QuyDinh.SoLanHongDeCanhBao,
                DieuKien = KiemTraDieuKienTiepNhan(yc),
                LichSuThietBi = await _repository.GetLichSuThietBiAsync(yc.MaThietBi, yc.MaYeuCau, 5),
                NhanXetTiepNhan = yc.NhanXetTiepNhan ?? string.Empty
            };
        }

        // 8.3. Kiểm tra điều kiện trước khi tiếp nhận
        private static List<DieuKienTiepNhanItem> KiemTraDieuKienTiepNhan(YeuCauSuaChua yc)
        {
            var ds = new List<DieuKienTiepNhanItem>();

            // 1. Yêu cầu tồn tại và chưa bị hủy
            bool chuaHuy = yc.TrangThai != HangSoNghiepVu.TrangThaiYeuCau.DaHuy;
            ds.Add(new DieuKienTiepNhanItem
            {
                MoTa = "Yêu cầu tồn tại và chưa bị hủy",
                Dat = chuaHuy,
                GhiChu = chuaHuy ? null : "Yêu cầu đã bị hủy."
            });

            // 2. Chưa có kết quả xét tiếp nhận trước đó (đúng luồng: chỉ "Chờ tiếp nhận" mới được xét)
            bool chuaXet = yc.TrangThai == HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan && yc.NgayXuLy == null;
            ds.Add(new DieuKienTiepNhanItem
            {
                MoTa = "Yêu cầu chưa có kết quả xét tiếp nhận trước đó",
                Dat = chuaXet,
                GhiChu = chuaXet ? null : $"Yêu cầu đang ở trạng thái \"{yc.TrangThai}\"."
            });

            // 3. Thiết bị tồn tại và còn "Đang sử dụng"
            bool thietBiOk = yc.ThietBi != null && yc.ThietBi.TrangThai == HangSoNghiepVu.TrangThaiThietBi.DangSuDung;
            ds.Add(new DieuKienTiepNhanItem
            {
                MoTa = "Thiết bị đang ở trạng thái \"Đang sử dụng\"",
                Dat = thietBiOk,
                GhiChu = thietBiOk ? null : $"Thiết bị hiện ở trạng thái \"{yc.ThietBi?.TrangThai ?? "không tồn tại"}\"."
            });

            // 4. Người yêu cầu còn hoạt động 
            // Có hồ sơ: xét hồ sơ + tài khoản của người yêu cầu.
            // Admin tạo hộ (không có hồ sơ): xét tài khoản Admin đã tạo yêu cầu.
            string ttNguoi = yc.NguoiYeuCau != null
                ? yc.NguoiYeuCau.TrangThai
                : (yc.TaiKhoanTao != null ? HangSoNghiepVu.TrangThaiHoatDong.HoatDong : string.Empty);
            // Thiếu hồ sơ/tài khoản phải được coi là không hợp lệ
            string ttTaiKhoan = yc.NguoiYeuCau != null
                ? yc.NguoiYeuCau.TaiKhoan?.TrangThai ?? string.Empty
                : yc.TaiKhoanTao?.TrangThai ?? string.Empty;
            bool nguoiOk = ttNguoi == HangSoNghiepVu.TrangThaiHoatDong.HoatDong && ttTaiKhoan == HangSoNghiepVu.TrangThaiHoatDong.HoatDong;
            ds.Add(new DieuKienTiepNhanItem
            {
                MoTa = "Người yêu cầu còn hoạt động",
                Dat = nguoiOk,
                GhiChu = nguoiOk ? null : $"Hồ sơ: \"{ttNguoi}\", tài khoản: \"{ttTaiKhoan}\"."
            });

            // 5. Yêu cầu Bảo hành phải còn hạn bảo hành tại thời điểm tiếp nhận
            if (yc.LoaiYeuCau == HangSoNghiepVu.LoaiYeuCau.BaoHanh)
            {
                var han = yc.ThietBi?.HanBaoHanh;
                bool conHan = ConBaoHanh(han);
                ds.Add(new DieuKienTiepNhanItem
                {
                    MoTa = "Yêu cầu Bảo hành còn trong hạn bảo hành tại thời điểm tiếp nhận",
                    Dat = conHan,
                    GhiChu = han.HasValue
                        ? $"Hạn bảo hành: {han.Value:dd/MM/yyyy}" + (conHan ? "." : " (đã hết hạn).")
                        : "Thiết bị không có thông tin hạn bảo hành."
                });
            }
            else
            {
                ds.Add(new DieuKienTiepNhanItem
                {
                    MoTa = "Kiểm tra hạn bảo hành",
                    Dat = true,
                    GhiChu = $"Không áp dụng (loại yêu cầu: {yc.LoaiYeuCau})."
                });
            }

            return ds;
        }

        // 8.2 + 8.4. Tiếp nhận/Từ chối theo luồng trạng thái hợp lệ
        public async Task<(bool Success, string Message)> XuLyTiepNhanAsync(XetDuyetYeuCauViewModel model)
        {
            if (model == null || model.MaYeuCau <= 0)
                return (false, "Mã yêu cầu sửa chữa không hợp lệ.");

            var nhanXet = (model.NhanXetTiepNhan ?? string.Empty).Trim();
            if (nhanXet.Length < 3 || nhanXet.Length > 500)
                return (false, "Nhận xét tiếp nhận/lý do từ chối phải từ 3 đến 500 ký tự.");

            var yeuCau = await _repository.GetByIdWithDetailsAsync(model.MaYeuCau);
            if (yeuCau == null)
                return (false, "Không tìm thấy yêu cầu sửa chữa.");

            // Chỉ nhận hai quyết định hợp lệ, không cho người dùng gửi trạng thái tùy ý
            string trangThaiMoi = model.QuyetDinh switch
            {
                HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan => HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan,
                HangSoNghiepVu.TrangThaiYeuCau.TuChoi => HangSoNghiepVu.TrangThaiYeuCau.TuChoi,
                _ => string.Empty
            };
            if (trangThaiMoi.Length == 0)
                return (false, "Quyết định xử lý không hợp lệ.");

            // Luồng trạng thái: Chờ tiếp nhận chỉ được sang Đã tiếp nhận hoặc Từ chối
            var loiLuong = LuongTrangThaiYeuCau.KiemTra(yeuCau.TrangThai, trangThaiMoi);
            if (loiLuong != null)
                return (false, loiLuong);

            if (yeuCau.NgayXuLy != null)
                return (false, "Yêu cầu đã có kết quả xét tiếp nhận trước đó.");

            if (trangThaiMoi == HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan)
            {
                var loi = KiemTraDieuKienTiepNhan(yeuCau).Where(d => !d.Dat).ToList();
                if (loi.Count > 0)
                    return (false, "Chưa đủ điều kiện tiếp nhận: " + string.Join(" ", loi.Select(d => $"{d.MoTa} ({d.GhiChu})")));
            }

            // Cập nhật khi có người xử lý xong và không hiển thị nữa
            int rows = await _repository.CapNhatTrangThaiAsync(
                yeuCau.MaYeuCau, HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan, trangThaiMoi, nhanXet, DateTime.Now, chiKhiChuaXet: true);

            return rows == 1
                ? (true, $"Đã cập nhật yêu cầu #{yeuCau.MaYeuCau} sang trạng thái '{trangThaiMoi}'.")
                : (false, "Yêu cầu hoặc điều kiện tiếp nhận vừa thay đổi. Vui lòng tải lại trang và kiểm tra lại.");
        }

        // 8.5. Tải công việc kỹ thuật viên và thiết bị hỏng lặp lại
        public async Task<TaiCongViecViewModel> GetTaiKyThuatVienAsync()
        {
            int nguong = HangSoNghiepVu.QuyDinh.SoCongViecToiDaMoiKyThuatVien;

            var tatCa = await _repository.GetTatCaKyThuatVienAsync();
            var dangXuLy = await _repository.GetTaiCongViecKyThuatVienAsync();
            var daHoanThanh = await _repository.GetSoLichDaHoanThanhAsync();
            var gan = await _repository.GetLichGanNhatAsync();

            var ktvs = tatCa
                .Select(ktv =>
                {
                    int ma = ktv.MaKyThuatVien;
                    int so = dangXuLy.TryGetValue(ma, out var a) ? a : 0;
                    return new TaiKyThuatVienItem
                    {
                        MaKyThuatVien = ma,
                        KyThuatVien = ktv.HoTen,
                        TrangThai = ktv.TrangThai,
                        TrangThaiTaiKhoan = ktv.TaiKhoan?.TrangThai ?? "Không rõ",
                        SoCongViecDangXuLy = so,
                        SoLichDaHoanThanh = daHoanThanh.TryGetValue(ma, out var b) ? b : 0,
                        LichGanNhat = gan.TryGetValue(ma, out var c) ? c : null,
                        VuotMuc = so >= nguong
                    };
                })
                .OrderByDescending(x => x.SoCongViecDangXuLy)
                .ThenBy(x => x.KyThuatVien)
                .ToList();

            return new TaiCongViecViewModel { NguongCongViec = nguong, KyThuatViens = ktvs };
        }

        public async Task<ThietBiHongLapViewModel> GetThietBiHongLapAsync()
        {
            var thietBis = await _repository.GetThietBiHongLapAsync(MocBaoCao12Thang(), 20);
            foreach (var t in thietBis)
                t.CanhBao = t.SoLanSuaChuaHoanThanh >= HangSoNghiepVu.QuyDinh.SoLanHongDeCanhBao;

            return new ThietBiHongLapViewModel
            {
                NguongSoLanHong = HangSoNghiepVu.QuyDinh.SoLanHongDeCanhBao,
                SoThangXet = HangSoNghiepVu.QuyDinh.SoThangXetHongLap,
                ThietBis = thietBis
            };
        }

        public async Task<CanhBaoTaiKyThuatVien> KiemTraTaiKyThuatVienAsync(int maKyThuatVien)
        {
            var hoSo = maKyThuatVien > 0 ? await _repository.GetKyThuatVienAsync(maKyThuatVien) : null;
            var ten = hoSo?.HoTen ?? string.Empty;
            int so = hoSo is null ? 0 : await _repository.CountCongViecDangXuLyAsync(maKyThuatVien);
            int nguong = HangSoNghiepVu.QuyDinh.SoCongViecToiDaMoiKyThuatVien;

            var kq = new CanhBaoTaiKyThuatVien
            {
                MaKyThuatVien = maKyThuatVien,
                KyThuatVien = ten,
                SoCongViecDangXuLy = so,
                Nguong = nguong,
                VuotMuc = hoSo is null || so >= nguong      // đã đủ mức quy định => lập thêm sẽ vượt mức
            };
            if (kq.VuotMuc)
                kq.ThongBao = hoSo is null
                    ? "Không tìm thấy kỹ thuật viên. Vui lòng tải lại danh sách."
                    : $"Cảnh báo: kỹ thuật viên \"{ten}\" đang xử lý {so} yêu cầu (mức quy định tối đa {nguong}). " +
                              "Lập thêm lịch sẽ vượt mức, hãy cân nhắc phân công kỹ thuật viên khác.";
            return kq;
        }

        public async Task<CanhBaoThietBiHongLap> KiemTraThietBiHongLapAsync(int maThietBi)
        {
            int soLan = await _repository.CountSoLanSuaThanhCongAsync(maThietBi, MocBaoCao12Thang());
            int nguong = HangSoNghiepVu.QuyDinh.SoLanHongDeCanhBao;
            int soThang = HangSoNghiepVu.QuyDinh.SoThangXetHongLap;

            var kq = new CanhBaoThietBiHongLap
            {
                MaThietBi = maThietBi,
                SoLanSuaChuaHoanThanh = soLan,
                Nguong = nguong,
                SoThang = soThang,
                CanhBao = soLan >= nguong
            };
            if (kq.CanhBao)
                kq.ThongBao = $"Cảnh báo: thiết bị đã sửa chữa Hoàn thành {soLan} lần trong {soThang} tháng gần nhất " +
                              $"(từ {nguong} lần trở lên). Đề nghị cân nhắc thay thế hoặc thanh lý. " +
                              "Hệ thống không tự động đổi trạng thái hay thanh lý thiết bị.";
            return kq;
        }
    }
}

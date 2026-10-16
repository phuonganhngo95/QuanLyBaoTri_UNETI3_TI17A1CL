using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    public class TiepNhanYeuCauService : ITiepNhanYeuCauService
    {
        private readonly ITiepNhanYeuCauRepository _repository;

        public TiepNhanYeuCauService(ITiepNhanYeuCauRepository repository)
        {
            _repository = repository;
        }

        public async Task<DanhSachYeuCauXuLyViewModel> GetDanhSachYeuCauAsync(DanhSachYeuCauXuLyViewModel filter)
        {
            var query = _repository.GetQueryableYeuCau();

            // 1. Tìm kiếm (LINQ)
            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                var keyword = filter.SearchKeyword.Trim().ToLower();
                query = query.Where(y => y.NguoiYeuCau.HoTen.ToLower().Contains(keyword)
                                      || y.ThietBi.TenThietBi.ToLower().Contains(keyword));
            }

            // 2. Lọc (Filter)
            if (filter.MaLoaiThietBi.HasValue && filter.MaLoaiThietBi.Value > 0)
                query = query.Where(y => y.ThietBi.MaLoaiThietBi == filter.MaLoaiThietBi.Value);

            if (!string.IsNullOrWhiteSpace(filter.TrangThai))
                query = query.Where(y => y.TrangThai == filter.TrangThai);

            if (!string.IsNullOrWhiteSpace(filter.MucDoUuTien))
                query = query.Where(y => y.MucDoUuTien == filter.MucDoUuTien);

            if (filter.NgayGuiTu.HasValue)
                query = query.Where(y => y.NgayGui >= filter.NgayGuiTu.Value.Date);

            if (filter.NgayGuiDen.HasValue)
                query = query.Where(y => y.NgayGui < filter.NgayGuiDen.Value.Date.AddDays(1));

            // 3. Sắp xếp (Sort)
            query = filter.SortOrder switch
            {
                "ngaygui_asc" => query.OrderBy(y => y.NgayGui),
                "uutien_desc" => query.OrderByDescending(y => y.MucDoUuTien == "Khẩn cấp" ? 4 :
                                                              y.MucDoUuTien == "Cao" ? 3 :
                                                              y.MucDoUuTien == "Trung bình" ? 2 : 1)
                                      .ThenByDescending(y => y.NgayGui),
                _ => query.OrderByDescending(y => y.NgayGui)
            };

            // 4. Phân trang (Pagination)
            filter.TotalItems = await query.CountAsync();

            var pagedData = await query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var oneYearAgo = DateTime.Now.AddYears(-1);
            var now = DateTime.Now;

            filter.DanhSachYeuCau = new List<YeuCauSuaChuaItemViewModel>();
            foreach (var item in pagedData)
            {
                var soLanSua = await _repository.CountSoLanSuaThanhCongAsync(item.MaThietBi, oneYearAgo);
                bool isBaoHanhHopLe = item.LoaiYeuCau != "Bảo hành" || (item.ThietBi.HanBaoHanh.HasValue && item.ThietBi.HanBaoHanh.Value >= now);

                filter.DanhSachYeuCau.Add(new YeuCauSuaChuaItemViewModel
                {
                    MaYeuCau = item.MaYeuCau,
                    HoTenNguoiYeuCau = item.NguoiYeuCau.HoTen,
                    TenThietBi = item.ThietBi.TenThietBi,
                    TenLoaiThietBi = item.ThietBi.LoaiThietBi?.TenLoaiThietBi ?? "",
                    LoaiYeuCau = item.LoaiYeuCau,
                    MucDoUuTien = item.MucDoUuTien,
                    NgayGui = item.NgayGui,
                    TrangThai = item.TrangThai,
                    IsBaoHanhHopLe = isBaoHanhHopLe,
                    SoLanSuaTrong12Thang = soLanSua
                });
            }

            filter.DanhSachLoaiThietBi = await _repository.GetDanhSachLoaiThietBiAsync();
            return filter;
        }

        public async Task<XetDuyetYeuCauViewModel?> GetThongTinXetDuyetAsync(int maYeuCau)
        {
            var yeuCau = await _repository.GetByIdWithDetailsAsync(maYeuCau);
            if (yeuCau == null) return null;

            var oneYearAgo = DateTime.Now.AddYears(-1);
            var soLanSua = await _repository.CountSoLanSuaThanhCongAsync(yeuCau.MaThietBi, oneYearAgo);
            var now = DateTime.Now;

            return new XetDuyetYeuCauViewModel
            {
                MaYeuCau = yeuCau.MaYeuCau,
                HoTenNguoiYeuCau = yeuCau.NguoiYeuCau.HoTen,
                DonViNguoiYeuCau = yeuCau.NguoiYeuCau.DonVi,
                TenThietBi = yeuCau.ThietBi.TenThietBi,
                SoSeri = yeuCau.ThietBi.SoSeri,
                TrangThaiThietBi = yeuCau.ThietBi.TrangThai,
                HanBaoHanh = yeuCau.ThietBi.HanBaoHanh,
                ConBaoHanh = yeuCau.ThietBi.HanBaoHanh.HasValue && yeuCau.ThietBi.HanBaoHanh.Value >= now,
                LoaiYeuCau = yeuCau.LoaiYeuCau,
                MucDoUuTien = yeuCau.MucDoUuTien,
                MoTaSuCo = yeuCau.MoTaSuCo,
                NgayGui = yeuCau.NgayGui,
                TrangThaiHienTai = yeuCau.TrangThai,
                SoLanSuaThanhCong12Thang = soLanSua,
                CanhBaoThanhLy = soLanSua >= 3,
                NhanXetTiepNhan = yeuCau.NhanXetTiepNhan ?? ""
            };
        }

        public async Task<(bool Success, string Message)> XuLyTiepNhanAsync(XetDuyetYeuCauViewModel model)
        {
            var yeuCau = await _repository.GetByIdWithDetailsAsync(model.MaYeuCau);
            if (yeuCau == null)
                return (false, "Không tìm thấy yêu cầu sửa chữa.");

            // Nghiệp vụ kiểm tra luồng trạng thái
            if (yeuCau.TrangThai != "Chờ tiếp nhận")
                return (false, $"Yêu cầu đang ở trạng thái '{yeuCau.TrangThai}', không thể xét duyệt tiếp nhận.");

            if (model.QuyếtDinh == "Đã tiếp nhận")
            {
                if (yeuCau.ThietBi == null || yeuCau.ThietBi.TrangThai != "Đang sử dụng")
                    return (false, "Thiết bị không tồn tại hoặc không ở trạng thái 'Đang sử dụng'.");

                if (yeuCau.NguoiYeuCau == null || (yeuCau.NguoiYeuCau.TrangThai != "Hoạt động" && yeuCau.NguoiYeuCau.TrangThai != "Đang làm việc"))
                    return (false, "Người gửi yêu cầu hiện không còn hoạt động.");

                if (yeuCau.LoaiYeuCau == "Bảo hành" && (!yeuCau.ThietBi.HanBaoHanh.HasValue || yeuCau.ThietBi.HanBaoHanh.Value < DateTime.Now))
                    return (false, "Yêu cầu loại 'Bảo hành' nhưng thiết bị đã hết hạn bảo hành. Vui lòng từ chối yêu cầu.");

                yeuCau.TrangThai = "Đã tiếp nhận";
            }
            else if (model.QuyếtDinh == "Từ chối")
            {
                yeuCau.TrangThai = "Từ chối";
            }
            else
            {
                return (false, "Quyết định xử lý không hợp lệ.");
            }

            yeuCau.NgayXuLy = DateTime.Now;
            yeuCau.NhanXetTiepNhan = model.NhanXetTiepNhan.Trim();

            await _repository.SaveChangesAsync();
            return (true, $"Đã cập nhật yêu cầu thành công sang trạng thái '{yeuCau.TrangThai}'.");
        }

        public async Task<List<TaiCongViecKyThuatVienViewModel>> GetBaoCaoTaiCongViecAsync()
        {
            var dict = await _repository.GetTaiCongViecKyThuatVienAsync();
            return dict.Select(x => new TaiCongViecKyThuatVienViewModel
            {
                TenKyThuatVien = x.Key,
                SoCongViecDangXuLy = x.Value
            }).ToList();
        }
    }
}

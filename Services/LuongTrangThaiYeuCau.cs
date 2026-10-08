// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Quản lý luồng trạng thái yêu cầu sửa chữa
// (chỉ cho phép các bước chuyển hợp lệ, không cập nhật tùy ý).
using static QuanLyBaoTri_UNETI3_TI17A1CL.Services.HangSo;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    /// <summary>
    /// Bảng chuyển trạng thái hợp lệ của YeuCauSuaChua.
    ///
    /// Chờ tiếp nhận -> Đã tiếp nhận -> Chờ sửa chữa -> Đã sửa chữa -> Hoàn thành / Không sửa được
    /// Nhánh khác:  Chờ tiếp nhận -> Từ chối
    ///              Chờ tiếp nhận / Đã tiếp nhận (chưa có lịch) -> Đã hủy
    ///              Chờ sửa chữa -> Đã tiếp nhận (khi hủy lịch sửa chữa, theo mục 9.3)
    ///
    /// Module 5 (lập lịch, kết quả) nên gọi KiemTra(...) trước khi đổi TrangThai để dùng chung một luật.
    /// </summary>
    public static class LuongTrangThaiYeuCau
    {
        private static readonly IReadOnlyDictionary<string, string[]> LuongHopLe =
            new Dictionary<string, string[]>
            {
                [TrangThaiYeuCau.ChoTiepNhan] = new[] { TrangThaiYeuCau.DaTiepNhan, TrangThaiYeuCau.TuChoi, TrangThaiYeuCau.DaHuy },
                [TrangThaiYeuCau.DaTiepNhan] = new[] { TrangThaiYeuCau.ChoSuaChua, TrangThaiYeuCau.DaHuy },
                [TrangThaiYeuCau.ChoSuaChua] = new[] { TrangThaiYeuCau.DaSuaChua, TrangThaiYeuCau.DaTiepNhan },
                [TrangThaiYeuCau.DaSuaChua] = new[] { TrangThaiYeuCau.HoanThanh, TrangThaiYeuCau.KhongSuaDuoc },
                // Trạng thái cuối: không chuyển tiếp được nữa
                [TrangThaiYeuCau.TuChoi] = Array.Empty<string>(),
                [TrangThaiYeuCau.HoanThanh] = Array.Empty<string>(),
                [TrangThaiYeuCau.KhongSuaDuoc] = Array.Empty<string>(),
                [TrangThaiYeuCau.DaHuy] = Array.Empty<string>()
            };

        /// <summary>Danh sách trạng thái có thể chuyển tới từ trạng thái hiện tại.</summary>
        public static IReadOnlyList<string> TrangThaiKeTiep(string? trangThaiHienTai)
        {
            if (trangThaiHienTai != null && LuongHopLe.TryGetValue(trangThaiHienTai, out var ds))
                return ds;
            return Array.Empty<string>();
        }

        public static bool CoTheChuyen(string? tu, string? den)
            => den != null && TrangThaiKeTiep(tu).Contains(den);

        /// <summary>Trả về thông báo lỗi nếu bước chuyển không hợp lệ, null nếu hợp lệ.</summary>
        public static string? KiemTra(string? tu, string? den)
        {
            if (CoTheChuyen(tu, den)) return null;

            if (LaTrangThaiCuoi(tu))
                return $"Yêu cầu đang ở trạng thái cuối \"{tu}\", không thể chuyển sang \"{den}\".";

            return $"Không được chuyển yêu cầu từ \"{tu}\" sang \"{den}\" (sai luồng trạng thái).";
        }

        public static bool LaTrangThaiCuoi(string? trangThai)
            => trangThai != null && LuongHopLe.ContainsKey(trangThai) && LuongHopLe[trangThai].Length == 0;

        // ----- Các "cổng" nghiệp vụ dùng chung cho các module -----

        /// <summary>Chỉ yêu cầu Chờ tiếp nhận mới được xét tiếp nhận/từ chối.</summary>
        public static bool CoTheXetTiepNhan(string? trangThai) => trangThai == TrangThaiYeuCau.ChoTiepNhan;

        /// <summary>Chỉ yêu cầu Đã tiếp nhận mới được lập lịch sửa chữa (Từ chối thì không).</summary>
        public static bool CoTheLapLich(string? trangThai) => trangThai == TrangThaiYeuCau.DaTiepNhan;

        /// <summary>Chỉ yêu cầu Đã sửa chữa mới được ghi nhận kết quả cuối cùng.</summary>
        public static bool CoTheNhapKetQua(string? trangThai) => trangThai == TrangThaiYeuCau.DaSuaChua;

        public static bool CoTheHuy(string? trangThai) => CoTheChuyen(trangThai, TrangThaiYeuCau.DaHuy);
    }
}

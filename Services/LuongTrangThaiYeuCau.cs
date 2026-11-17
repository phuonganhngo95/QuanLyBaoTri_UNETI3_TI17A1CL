// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Quản lý luồng trạng thái yêu cầu sửa chữa
using static QuanLyBaoTri_UNETI3_TI17A1CL.Constants.HangSoNghiepVu;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    public static class LuongTrangThaiYeuCau
    {
        private static readonly IReadOnlyDictionary<string, string[]> LuongHopLe =
            new Dictionary<string, string[]>
            {
                [TrangThaiYeuCau.ChoTiepNhan] = new[] { TrangThaiYeuCau.DaTiepNhan, TrangThaiYeuCau.TuChoi, TrangThaiYeuCau.DaHuy },
                [TrangThaiYeuCau.DaTiepNhan] = new[] { TrangThaiYeuCau.ChoSuaChua, TrangThaiYeuCau.DaHuy },
                // Kỹ thuật viên nhập kết quả: Hoàn thành -> Hoàn thành ngay; Không sửa được -> Đã sửa chữa (chờ Điều phối xác nhận)
                [TrangThaiYeuCau.ChoSuaChua] = new[] { TrangThaiYeuCau.DaSuaChua, TrangThaiYeuCau.HoanThanh, TrangThaiYeuCau.KhongSuaDuoc, TrangThaiYeuCau.DaTiepNhan },
                [TrangThaiYeuCau.DaSuaChua] = new[] { TrangThaiYeuCau.HoanThanh, TrangThaiYeuCau.KhongSuaDuoc },
                // Trạng thái: không chuyển tiếp được nữa
                [TrangThaiYeuCau.TuChoi] = Array.Empty<string>(),
                [TrangThaiYeuCau.HoanThanh] = Array.Empty<string>(),
                [TrangThaiYeuCau.KhongSuaDuoc] = Array.Empty<string>(),
                [TrangThaiYeuCau.DaHuy] = Array.Empty<string>()
            };

        // Danh sách trạng thái có thể chuyển tới từ trạng thái hiện tại
        public static IReadOnlyList<string> TrangThaiKeTiep(string? trangThaiHienTai)
        {
            if (trangThaiHienTai != null && LuongHopLe.TryGetValue(trangThaiHienTai, out var ds))
                return ds;
            return Array.Empty<string>();
        }

        public static bool CoTheChuyen(string? tu, string? den)
            => den != null && TrangThaiKeTiep(tu).Contains(den);

        // Trả về thông báo lỗi nếu bước chuyển không hợp lệ, null nếu hợp lệ
        public static string? KiemTra(string? tu, string? den)
        {
            if (CoTheChuyen(tu, den)) return null;

            if (LaTrangThaiCuoi(tu))
                return $"Yêu cầu đang ở trạng thái cuối \"{tu}\", không thể chuyển sang \"{den}\".";

            return $"Không được chuyển yêu cầu từ \"{tu}\" sang \"{den}\" (sai luồng trạng thái).";
        }

        public static bool LaTrangThaiCuoi(string? trangThai)
            => trangThai != null && LuongHopLe.ContainsKey(trangThai) && LuongHopLe[trangThai].Length == 0;

        // ----- Các nghiệp vụ dùng chung cho các module -----

        // Chỉ yêu cầu Chờ tiếp nhận mới được xét tiếp nhận/từ chối
        public static bool CoTheXetTiepNhan(string? trangThai) => trangThai == TrangThaiYeuCau.ChoTiepNhan;

        // Chỉ yêu cầu Đã tiếp nhận mới được lập lịch sửa chữa (Từ chối thì không)
        public static bool CoTheLapLich(string? trangThai) => trangThai == TrangThaiYeuCau.DaTiepNhan;

        // Chỉ yêu cầu Đã sửa chữa mới được ghi nhận kết quả cuối cùng
        public static bool CoTheNhapKetQua(string? trangThai) => trangThai == TrangThaiYeuCau.DaSuaChua;

        public static bool CoTheHuy(string? trangThai) => CoTheChuyen(trangThai, TrangThaiYeuCau.DaHuy);
    }
}

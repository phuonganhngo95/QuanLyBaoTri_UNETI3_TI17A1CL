// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Hằng số trạng thái/nghiệp vụ dùng chung cho tiếp nhận,
// xét duyệt và quản lý luồng trạng thái yêu cầu sửa chữa.
namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    /// <summary>
    /// Các giá trị chuỗi cố định (khớp với đề bài và Seed data). Module 5 có thể dùng lại
    /// để tránh viết trực tiếp chuỗi "Chờ sửa chữa", "Đã tiếp nhận"... rải rác trong code.
    /// </summary>
    public static class HangSo
    {
        public static class VaiTro
        {
            public const string Admin = "Admin";
            public const string DieuPhoi = "Điều phối kỹ thuật";
            public const string NguoiDung = "Người dùng";
        }

        public static class TrangThaiHoatDong
        {
            public const string HoatDong = "Hoạt động";
        }

        public static class TrangThaiYeuCau
        {
            public const string ChoTiepNhan = "Chờ tiếp nhận";
            public const string DaTiepNhan = "Đã tiếp nhận";
            public const string TuChoi = "Từ chối";
            public const string ChoSuaChua = "Chờ sửa chữa";
            public const string DaSuaChua = "Đã sửa chữa";
            public const string HoanThanh = "Hoàn thành";
            public const string KhongSuaDuoc = "Không sửa được";
            public const string DaHuy = "Đã hủy";

            public static readonly string[] TatCa =
            {
                ChoTiepNhan, DaTiepNhan, ChoSuaChua, DaSuaChua, HoanThanh, KhongSuaDuoc, TuChoi, DaHuy
            };

            /// <summary>Các trạng thái được coi là "đang xử lý" (chưa kết thúc).</summary>
            public static readonly string[] DangXuLy =
            {
                ChoTiepNhan, DaTiepNhan, ChoSuaChua, DaSuaChua
            };
        }

        public static class MucUuTien
        {
            public const string Thap = "Thấp";
            public const string TrungBinh = "Trung bình";
            public const string Cao = "Cao";
            public const string KhanCap = "Khẩn cấp";

            public static readonly string[] TatCa = { Thap, TrungBinh, Cao, KhanCap };
        }

        public static class LoaiYeuCau
        {
            public const string BaoHanh = "Bảo hành";
            public const string SuaChua = "Sửa chữa";
            public const string BaoTriDinhKy = "Bảo trì định kỳ";
        }

        public static class TrangThaiThietBi
        {
            public const string DangSuDung = "Đang sử dụng";
            public const string DangSuaChua = "Đang sửa chữa";
            public const string NgungSuDung = "Ngừng sử dụng";
            public const string DaThanhLy = "Đã thanh lý";
        }

        public static class TrangThaiLich
        {
            public const string DaLenLich = "Đã lên lịch";
            public const string DaHoanThanh = "Đã hoàn thành";
            public const string DaHuy = "Đã hủy";
        }

        public static class KetQuaSuaChua
        {
            public const string HoanThanh = "Hoàn thành";
            public const string KhongSuaDuoc = "Không sửa được";
        }

        /// <summary>Các ngưỡng quy định trong đề bài (mục 8.5).</summary>
        public static class QuyDinh
        {
            /// <summary>Số yêu cầu "Chờ sửa chữa" tối đa của một kỹ thuật viên (ví dụ 05).</summary>
            public const int SoCongViecToiDaMoiKyThuatVien = 5;

            /// <summary>Số lần sửa chữa Hoàn thành từ ngưỡng này trở lên thì cảnh báo thay thế/thanh lý.</summary>
            public const int SoLanHongDeCanhBao = 3;

            /// <summary>Khoảng thời gian xét thiết bị hỏng lặp lại (tháng).</summary>
            public const int SoThangXetHongLap = 12;

            public const int KichThuocTrang = 10;
        }
    }
}

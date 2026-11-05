// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Hiển thị trạng thái/ưu tiên trong View
using QuanLyBaoTri_UNETI3_TI17A1CL.Constants;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public static class YeuCauHienThi
    {
        public static string PillTrangThai(string? trangThai) => trangThai switch
        {
            HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan => "cho",
            HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan => "tiep-nhan",
            HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua => "cho-sua",
            HangSoNghiepVu.TrangThaiYeuCau.DaSuaChua => "da-sua",
            HangSoNghiepVu.TrangThaiYeuCau.HoanThanh => "xong",
            HangSoNghiepVu.TrangThaiYeuCau.KhongSuaDuoc => "khong-sua",
            HangSoNghiepVu.TrangThaiYeuCau.TuChoi => "tu-choi",
            HangSoNghiepVu.TrangThaiYeuCau.DaHuy => "huy",
            _ => "huy"
        };

        public static string PillUuTien(string? mucDo) => mucDo switch
        {
            HangSoNghiepVu.MucUuTien.KhanCap => "tu-choi",
            HangSoNghiepVu.MucUuTien.Cao => "cho",
            HangSoNghiepVu.MucUuTien.TrungBinh => "tiep-nhan",
            _ => "huy"
        };

        public static bool LaKhanCap(string? mucDo) => mucDo == HangSoNghiepVu.MucUuTien.KhanCap;

        public static string TienTe(decimal soTien) => soTien.ToString("N0") + " đ";

        // ----- Thanh tiến trình luồng trạng thái (trang Chi tiết) -----
        // Luồng chính gồm 5 bước; bước cuối là Hoàn thành hoặc Không sửa được
        public static readonly string[] CacBuocLuong =
        {
            HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan,
            HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan,
            HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua,
            HangSoNghiepVu.TrangThaiYeuCau.DaSuaChua,
            HangSoNghiepVu.TrangThaiYeuCau.HoanThanh
        };

        // Chỉ số bước hiện tại trong luồng chính; -1 nếu yêu cầu đã rẽ nhánh (Từ chối / Đã hủy)
        public static int ChiSoBuoc(string? trangThai) => trangThai switch
        {
            HangSoNghiepVu.TrangThaiYeuCau.ChoTiepNhan => 0,
            HangSoNghiepVu.TrangThaiYeuCau.DaTiepNhan => 1,
            HangSoNghiepVu.TrangThaiYeuCau.ChoSuaChua => 2,
            HangSoNghiepVu.TrangThaiYeuCau.DaSuaChua => 3,
            HangSoNghiepVu.TrangThaiYeuCau.HoanThanh => 4,
            HangSoNghiepVu.TrangThaiYeuCau.KhongSuaDuoc => 4,
            _ => -1
        };

        // Tên hiển thị của bước cuối (Hoàn thành hoặc Không sửa được)
        public static string TenBuoc(int chiSo, string? trangThai)
            => chiSo == 4 && trangThai == HangSoNghiepVu.TrangThaiYeuCau.KhongSuaDuoc
                ? HangSoNghiepVu.TrangThaiYeuCau.KhongSuaDuoc
                : CacBuocLuong[chiSo];
    }
}

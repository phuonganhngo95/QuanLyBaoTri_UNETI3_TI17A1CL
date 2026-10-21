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
    }
}

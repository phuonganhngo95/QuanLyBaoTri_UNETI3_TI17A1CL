// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Helper hiển thị (màu badge trạng thái/mức ưu tiên) cho các View.
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public static class YeuCauHienThi
    {
        // Trả về tên class qt-pill trong app-theme.css (cùng bộ màu với trang chủ)
        public static string PillTrangThai(string? trangThai) => trangThai switch
        {
            HangSo.TrangThaiYeuCau.ChoTiepNhan => "cho",
            HangSo.TrangThaiYeuCau.DaTiepNhan => "tiep-nhan",
            HangSo.TrangThaiYeuCau.ChoSuaChua => "cho-sua",
            HangSo.TrangThaiYeuCau.DaSuaChua => "da-sua",
            HangSo.TrangThaiYeuCau.HoanThanh => "xong",
            HangSo.TrangThaiYeuCau.KhongSuaDuoc => "khong-sua",
            HangSo.TrangThaiYeuCau.TuChoi => "tu-choi",
            HangSo.TrangThaiYeuCau.DaHuy => "huy",
            _ => "huy"
        };

        public static string PillUuTien(string? mucDo) => mucDo switch
        {
            HangSo.MucUuTien.KhanCap => "tu-choi",
            HangSo.MucUuTien.Cao => "cho",
            HangSo.MucUuTien.TrungBinh => "tiep-nhan",
            _ => "huy"
        };

        public static bool LaKhanCap(string? mucDo) => mucDo == HangSo.MucUuTien.KhanCap;

        public static string TienTe(decimal soTien) => soTien.ToString("N0") + " đ";
    }
}

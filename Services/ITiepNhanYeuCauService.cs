// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Interface nghiệp vụ tiếp nhận, xét duyệt và kiểm soát tải công việc.
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    public interface ITiepNhanYeuCauService
    {
        Task<DanhSachYeuCauXuLyViewModel> GetDanhSachYeuCauAsync(DanhSachYeuCauXuLyViewModel filter);
        Task<ChiTietYeuCauViewModel?> GetChiTietAsync(int maYeuCau);
        Task<XetDuyetYeuCauViewModel?> GetThongTinXetDuyetAsync(int maYeuCau);
        Task<(bool Success, string Message)> XuLyTiepNhanAsync(XetDuyetYeuCauViewModel model);
        Task<TaiCongViecViewModel> GetTaiKyThuatVienAsync();
        Task<ThietBiHongLapViewModel> GetThietBiHongLapAsync();

        /// <summary>Module 5 gọi khi lập lịch: cảnh báo nếu kỹ thuật viên đã đủ/vượt mức công việc quy định.</summary>
        Task<CanhBaoTaiKyThuatVien> KiemTraTaiKyThuatVienAsync(string kyThuatVien);

        /// <summary>Cảnh báo thiết bị hỏng từ 03 lần trở lên trong 12 tháng gần nhất.</summary>
        Task<CanhBaoThietBiHongLap> KiemTraThietBiHongLapAsync(int maThietBi);
    }
}

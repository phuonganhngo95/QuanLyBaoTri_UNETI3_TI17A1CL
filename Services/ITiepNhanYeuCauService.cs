using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services
{
    public interface ITiepNhanYeuCauService
    {
        Task<DanhSachYeuCauXuLyViewModel> GetDanhSachYeuCauAsync(DanhSachYeuCauXuLyViewModel filter);
        Task<XetDuyetYeuCauViewModel?> GetThongTinXetDuyetAsync(int maYeuCau);
        Task<(bool Success, string Message)> XuLyTiepNhanAsync(XetDuyetYeuCauViewModel model);
        Task<List<TaiCongViecKyThuatVienViewModel>> GetBaoCaoTaiCongViecAsync();
    }
}

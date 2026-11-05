// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Interface truy vấn dữ liệu cho tiếp nhận, xét duyệt yêu cầu và kiểm soát tải công việc.
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Repositories
{
    public interface ITiepNhanYeuCauRepository
    {
        IQueryable<YeuCauSuaChua> GetQueryableYeuCau();
        Task<YeuCauSuaChua?> GetByIdWithDetailsAsync(int maYeuCau);
        Task<YeuCauSuaChua?> GetChiTietAsync(int maYeuCau);
        Task<List<LichSuThietBiItem>> GetLichSuThietBiAsync(int maThietBi, int loaiTruMaYeuCau, int soLuong);
        Task<List<LoaiThietBi>> GetDanhSachLoaiThietBiAsync();

        // Thống kê nhanh cho đầu trang danh sách (đếm trên SQL, không tải dữ liệu về)
        Task<Dictionary<string, int>> DemYeuCauTheoTrangThaiAsync();
        Task<int> DemKhanCapDangXuLyAsync();

        // Đếm số lần sửa chữa Hoàn thành trong khoảng thời gian (dựa trên KetQuaSuaChua)
        Task<int> CountSoLanSuaThanhCongAsync(int maThietBi, DateTime fromDate);
        Task<Dictionary<int, int>> CountSoLanSuaThanhCongTheoThietBiAsync(IEnumerable<int> maThietBis, DateTime fromDate);
        Task<List<ThietBiHongLapItem>> GetThietBiHongLapAsync(DateTime fromDate, int soLuong);

        // Tải công việc kỹ thuật viên
        Task<int> CountCongViecDangXuLyAsync(int maKyThuatVien);
        Task<Dictionary<int, int>> GetTaiCongViecKyThuatVienAsync();
        Task<Dictionary<int, int>> GetSoLichDaHoanThanhAsync();
        Task<Dictionary<int, DateTime>> GetLichGanNhatAsync();
        Task<List<KyThuatVien>> GetTatCaKyThuatVienAsync();
        Task<KyThuatVien?> GetKyThuatVienAsync(int maKyThuatVien);

        // Cập nhật nguyên tử: chỉ ghi khi yêu cầu còn đúng trạng thái cũ. Trả về số dòng được cập nhật.
        Task<int> CapNhatTrangThaiAsync(int maYeuCau, string trangThaiCu, string trangThaiMoi, string nhanXet, DateTime ngayXuLy, bool chiKhiChuaXet);
    }
}

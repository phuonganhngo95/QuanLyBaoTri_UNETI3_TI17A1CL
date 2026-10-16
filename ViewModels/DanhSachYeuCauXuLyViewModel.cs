using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class DanhSachYeuCauXuLyViewModel
    {
        // 1. Bộ lọc & Tìm kiếm
        public string? SearchKeyword { get; set; } // Tìm theo tên người yêu cầu hoặc tên thiết bị
        public int? MaLoaiThietBi { get; set; }
        public string? TrangThai { get; set; }
        public string? MucDoUuTien { get; set; }
        public DateTime? NgayGuiTu { get; set; }
        public DateTime? NgayGuiDen { get; set; }
        public string? SortOrder { get; set; } // Sắp xếp theo ngày gửi hoặc mức độ ưu tiên

        // 2. Dữ liệu phân trang
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        // 3. Danh sách hiển thị
        //public List<YeuCauSuaChuaItemViewModel> DanhSachYeuCau { get; set; } = new();

        // 4. Danh mục loại thiết bị phục vụ dropdown lọc
        public List<LoaiThietBi> DanhSachLoaiThietBi { get; set; } = new();
        public List<YeuCauSuaChuaItemViewModel> DanhSachYeuCau { get; set; } = new();
    }
}

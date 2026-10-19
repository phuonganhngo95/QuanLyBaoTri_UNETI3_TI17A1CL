// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - ViewModel danh sách yêu cầu (tìm kiếm, lọc, sắp xếp, phân trang)
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class DanhSachYeuCauXuLyViewModel
    {
        public const string SapXepNgayMoi = "ngaygui_desc";
        public const string SapXepNgayCu = "ngaygui_asc";
        public const string SapXepUuTienGiam = "uutien_desc";
        public const string SapXepUuTienTang = "uutien_asc";

        // 1. Tìm kiếm
        public string? TenNguoiYeuCau { get; set; }   // Tìm theo họ tên người yêu cầu
        public string? TenThietBi { get; set; }       // Tìm theo tên thiết bị

        // 2. Lọc
        public int? MaLoaiThietBi { get; set; }
        public string? TrangThai { get; set; }
        public string? MucDoUuTien { get; set; }
        public DateTime? NgayGuiTu { get; set; }
        public DateTime? NgayGuiDen { get; set; }

        // 3. Sắp xếp theo mức độ ưu tiên hoặc ngày gửi
        public string? SortOrder { get; set; } = SapXepNgayMoi;

        // 4. Phân trang
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)Math.Max(1, PageSize)));

        [BindNever]
        public string? LoiBoLoc { get; set; }

        // 5. Dữ liệu hiển thị
        public List<LoaiThietBi> DanhSachLoaiThietBi { get; set; } = new();
        public List<YeuCauSuaChuaItemViewModel> DanhSachYeuCau { get; set; } = new();

        // Các values cho liên kết phân trang: giữ nguyên toàn bộ từ khóa, bộ lọc và kiểu sắp xếp
        public Dictionary<string, string> ToRouteValues(int trang)
        {
            var d = new Dictionary<string, string> { 
                [nameof(PageIndex)] = trang.ToString() 
            };
            if (!string.IsNullOrWhiteSpace(TenNguoiYeuCau)) 
                d[nameof(TenNguoiYeuCau)] = TenNguoiYeuCau;
            if (!string.IsNullOrWhiteSpace(TenThietBi)) 
                d[nameof(TenThietBi)] = TenThietBi;
            if (MaLoaiThietBi.HasValue) 
                d[nameof(MaLoaiThietBi)] = MaLoaiThietBi.Value.ToString();
            if (!string.IsNullOrWhiteSpace(TrangThai)) 
                d[nameof(TrangThai)] = TrangThai;
            if (!string.IsNullOrWhiteSpace(MucDoUuTien)) 
                d[nameof(MucDoUuTien)] = MucDoUuTien;
            if (NgayGuiTu.HasValue) 
                d[nameof(NgayGuiTu)] = NgayGuiTu.Value.ToString("yyyy-MM-dd");
            if (NgayGuiDen.HasValue) 
                d[nameof(NgayGuiDen)] = NgayGuiDen.Value.ToString("yyyy-MM-dd");
            if (!string.IsNullOrWhiteSpace(SortOrder)) 
                d[nameof(SortOrder)] = SortOrder;
            return d;
        }
    }
}

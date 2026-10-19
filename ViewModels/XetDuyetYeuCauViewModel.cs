// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - ViewModel xét tiếp nhận/từ chối yêu cầu.
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class XetDuyetYeuCauViewModel
    {
        public int MaYeuCau { get; set; }

        [BindNever] 
        public string HoTenNguoiYeuCau { get; set; } = string.Empty;
        [BindNever] 
        public string DonViNguoiYeuCau { get; set; } = string.Empty;
        [BindNever] 
        public string TenThietBi { get; set; } = string.Empty;
        [BindNever] 
        public string SoSeri { get; set; } = string.Empty;
        [BindNever] 
        public string TrangThaiThietBi { get; set; } = string.Empty;
        [BindNever] 
        public DateTime? HanBaoHanh { get; set; }
        [BindNever] 
        public bool ConBaoHanh { get; set; }
        [BindNever] 
        public int? SoNgayBaoHanhConLai { get; set; }
        [BindNever] 
        public string LoaiYeuCau { get; set; } = string.Empty;
        [BindNever] 
        public string MucDoUuTien { get; set; } = string.Empty;
        [BindNever] 
        public string MoTaSuCo { get; set; } = string.Empty;
        [BindNever] 
        public DateTime NgayGui { get; set; }
        [BindNever] 
        public string TrangThaiHienTai { get; set; } = string.Empty;

        // Cảnh báo thiết bị hỏng lặp lại
        [BindNever]
        public int SoLanSuaThanhCong12Thang { get; set; }
        [BindNever] 
        public bool CanhBaoThanhLy { get; set; }

        // Điều kiện tiếp nhận và lịch sử thiết bị
        [BindNever] 
        public List<DieuKienTiepNhanItem> DieuKien { get; set; } = new();
        [BindNever] 
        public List<LichSuThietBiItem> LichSuThietBi { get; set; } = new();
        [BindNever] 
        public bool DatDuDieuKien => DieuKien.All(d => d.Dat);

        [Required(ErrorMessage = "Vui lòng chọn quyết định xử lý (Tiếp nhận hoặc Từ chối).")]
        [RegularExpression("^(Đã tiếp nhận|Từ chối)$", ErrorMessage = "Quyết định xử lý không hợp lệ.")]
        [Display(Name = "Quyết định xử lý")]
        public string QuyetDinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nhận xét tiếp nhận là bắt buộc.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Nhận xét phải từ 3 đến 500 ký tự.")]
        [Display(Name = "Nhận xét tiếp nhận / Lý do từ chối")]
        public string NhanXetTiepNhan { get; set; } = string.Empty;
    }
}

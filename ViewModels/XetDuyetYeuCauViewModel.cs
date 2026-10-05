using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class XetDuyetYeuCauViewModel
    {
        public int MaYeuCau { get; set; }

        // Thông tin hiển thị để đối chiếu nghiệp vụ
        public string HoTenNguoiYeuCau { get; set; } = string.Empty;
        public string DonViNguoiYeuCau { get; set; } = string.Empty;
        public string TenThietBi { get; set; } = string.Empty;
        public string SoSeri { get; set; } = string.Empty;
        public string TrangThaiThietBi { get; set; } = string.Empty;
        public DateTime? HanBaoHanh { get; set; }
        public bool ConBaoHanh { get; set; }
        public string LoaiYeuCau { get; set; } = string.Empty;
        public string MucDoUuTien { get; set; } = string.Empty;
        public string MoTaSuCo { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string TrangThaiHienTai { get; set; } = string.Empty;

        // Cảnh báo thiết bị hỏng lặp lại
        public int SoLanSuaThanhCong12Thang { get; set; }
        public bool CanhBaoThanhLy { get; set; }

        // Dữ liệu người dùng nhập vào
        [Required(ErrorMessage = "Vui lòng chọn quyết định xử lý (Tiếp nhận hoặc Từ chối).")]
        [Display(Name = "Quyết định xử lý")]
        public string QuyếtDinh { get; set; } = string.Empty; // "Đã tiếp nhận" hoặc "Từ chối"

        [Required(ErrorMessage = "Nhận xét tiếp nhận là bắt buộc.")]
        [StringLength(500, ErrorMessage = "Nhận xét không được vượt quá 500 ký tự.")]
        [Display(Name = "Nhận xét tiếp nhận / Lý do từ chối")]
        public string NhanXetTiepNhan { get; set; } = string.Empty;
    }
}

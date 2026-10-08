// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - ViewModel xét tiếp nhận/từ chối yêu cầu.
// Người dùng chỉ được gửi lên MaYeuCau, QuyetDinh và NhanXetTiepNhan; NgayXuLy/TrangThai do hệ thống ghi.
using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class XetDuyetYeuCauViewModel
    {
        public int MaYeuCau { get; set; }

        // ----- Thông tin hiển thị để đối chiếu nghiệp vụ (không nhận từ form) -----
        public string HoTenNguoiYeuCau { get; set; } = string.Empty;
        public string DonViNguoiYeuCau { get; set; } = string.Empty;
        public string TenThietBi { get; set; } = string.Empty;
        public string SoSeri { get; set; } = string.Empty;
        public string TrangThaiThietBi { get; set; } = string.Empty;
        public DateTime? HanBaoHanh { get; set; }
        public bool ConBaoHanh { get; set; }
        public int? SoNgayBaoHanhConLai { get; set; }
        public string LoaiYeuCau { get; set; } = string.Empty;
        public string MucDoUuTien { get; set; } = string.Empty;
        public string MoTaSuCo { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string TrangThaiHienTai { get; set; } = string.Empty;

        // Cảnh báo thiết bị hỏng lặp lại
        public int SoLanSuaThanhCong12Thang { get; set; }
        public bool CanhBaoThanhLy { get; set; }

        // Điều kiện trước khi tiếp nhận + lịch sử sửa chữa trước đó của thiết bị
        public List<DieuKienTiepNhanItem> DieuKien { get; set; } = new();
        public bool DatDuDieuKien => DieuKien.All(d => d.Dat);
        public List<LichSuThietBiItem> LichSuThietBi { get; set; } = new();

        // ----- Dữ liệu người dùng nhập -----
        [Required(ErrorMessage = "Vui lòng chọn quyết định xử lý (Tiếp nhận hoặc Từ chối).")]
        [Display(Name = "Quyết định xử lý")]
        public string QuyetDinh { get; set; } = string.Empty; // "Đã tiếp nhận" hoặc "Từ chối"

        [Required(ErrorMessage = "Nhận xét tiếp nhận là bắt buộc.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Nhận xét phải từ 3 đến 500 ký tự.")]
        [Display(Name = "Nhận xét tiếp nhận / Lý do từ chối")]
        public string NhanXetTiepNhan { get; set; } = string.Empty;
    }
}

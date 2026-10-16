// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: Model LichSuaChua (Module 5 - Lịch sửa chữa).

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class LichSuaChua : IValidatableObject
    {
        [Key]
        [Display(Name = "Mã lịch")]
        public int MaLich { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn yêu cầu sửa chữa")]
        [Display(Name = "Yêu cầu sửa chữa")]
        [ForeignKey(nameof(YeuCauSuaChua))]
        public int MaYeuCau { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        [Display(Name = "Thời gian bắt đầu")]
        public DateTime ThoiGianBatDau { get; set; } = DateTime.Now.AddHours(1);

        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        [Display(Name = "Thời gian kết thúc")]
        public DateTime ThoiGianKetThuc { get; set; } = DateTime.Now.AddHours(2);

        [Required(ErrorMessage = "Vui lòng nhập tên kỹ thuật viên")]
        [StringLength(100, ErrorMessage = "Tên kỹ thuật viên tối đa 100 ký tự")]
        [Display(Name = "Kỹ thuật viên")]
        public string KyThuatVien { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa điểm tối đa 200 ký tự")]
        [Display(Name = "Địa điểm")]
        public string? DiaDiem { get; set; }

        [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [StringLength(20)]
        [AllowedValues("Đã lên lịch", "Đã hoàn thành", "Đã hủy",
            ErrorMessage = "Trạng thái lịch không hợp lệ")]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Đã lên lịch";
        public YeuCauSuaChua? YeuCauSuaChua { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ThoiGianKetThuc <= ThoiGianBatDau)
            {
                yield return new ValidationResult(
                    "Thời gian kết thúc phải sau thời gian bắt đầu",
                    new[] { nameof(ThoiGianKetThuc) });
            }
            if (MaLich == 0)
            {
                var now = DateTime.Now;
                var dauPhutHienTai = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
                if (ThoiGianBatDau < dauPhutHienTai)
                {
                    yield return new ValidationResult(
                        "Thời gian sửa chữa không được nằm trong quá khứ",
                        new[] { nameof(ThoiGianBatDau) });
                }
            }
        }
    }
}

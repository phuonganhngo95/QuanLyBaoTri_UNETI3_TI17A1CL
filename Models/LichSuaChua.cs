// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: Model LichSuaChua (Module 5 - Lịch sửa chữa).

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public static class TrangThaiLichConst
    {
        public const string DaLenLich = "Đã lên lịch";
        public const string DaHoanThanh = "Đã hoàn thành";
        public const string DaHuy = "Đã hủy";
    }

    public class LichSuaChua : IValidatableObject
    {
        [Key]
        [Display(Name = "Mã lịch")]
        public int MaLich { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn yêu cầu sửa chữa")]
        [Display(Name = "Mã yêu cầu")]
        public int MaYeuCau { get; set; }

        [ForeignKey(nameof(MaYeuCau))]
        public YeuCauSuaChua? YeuCauSuaChua { get; set; }

        [Required(ErrorMessage = "Thời gian bắt đầu không được để trống")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = true)]
        [Display(Name = "Thời gian bắt đầu")]
        public DateTime ThoiGianBatDau { get; set; }

        [Required(ErrorMessage = "Thời gian kết thúc không được để trống")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = true)]
        [Display(Name = "Thời gian kết thúc")]
        public DateTime ThoiGianKetThuc { get; set; }

        [Required(ErrorMessage = "Tên kỹ thuật viên không được để trống")]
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

        [Required]
        [StringLength(30)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = TrangThaiLichConst.DaLenLich;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ThoiGianKetThuc <= ThoiGianBatDau)
            {
                yield return new ValidationResult(
                    "Thời gian kết thúc phải sau thời gian bắt đầu",
                    new[] { nameof(ThoiGianKetThuc) });
            }
        }
    }
}

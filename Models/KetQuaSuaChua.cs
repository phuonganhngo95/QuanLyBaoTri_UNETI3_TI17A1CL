// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: Model KetQuaSuaChua (Module 5 - Kết quả sửa chữa).
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class KetQuaSuaChua
    {
        [Key]
        [Display(Name = "Mã kết quả")]
        public int MaKetQua { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn yêu cầu sửa chữa")]
        [Display(Name = "Yêu cầu sửa chữa")]
        [ForeignKey(nameof(YeuCauSuaChua))]
        public int MaYeuCau { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nguyên nhân")]
        [StringLength(1000, ErrorMessage = "Nguyên nhân tối đa 1000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Nguyên nhân")]
        public string NguyenNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập cách khắc phục")]
        [StringLength(1000, ErrorMessage = "Cách khắc phục tối đa 1000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Cách khắc phục")]
        public string CachKhacPhuc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập chi phí linh kiện")]
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí linh kiện phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Display(Name = "Chi phí linh kiện")]
        public decimal ChiPhiLinhKien { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chi phí nhân công")]
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí nhân công phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Display(Name = "Chi phí nhân công")]
        public decimal ChiPhiNhanCong { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn kết quả")]
        [StringLength(20)]
        [AllowedValues("Hoàn thành", "Không sửa được",
            ErrorMessage = "Kết quả chỉ được là Hoàn thành hoặc Không sửa được")]
        [Display(Name = "Kết quả")]
        public string KetQua { get; set; } = "Hoàn thành";

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        [Display(Name = "Ngày cập nhật")]
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [NotMapped]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Display(Name = "Tổng chi phí")]
        public decimal TongChiPhi => ChiPhiLinhKien + ChiPhiNhanCong;

        public YeuCauSuaChua? YeuCauSuaChua { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class KetQuaSuaChuaCreateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn yêu cầu sửa chữa")]
        [Display(Name = "Yêu cầu sửa chữa")]
        public int MaYeuCau { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn lịch sửa chữa")]
        [Display(Name = "Lịch sửa chữa")]
        public int MaLich { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nguyên nhân")]
        [StringLength(1000, ErrorMessage = "Nguyên nhân tối đa 1000 ký tự")]
        [Display(Name = "Nguyên nhân")]
        public string NguyenNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập cách khắc phục")]
        [StringLength(1000, ErrorMessage = "Cách khắc phục tối đa 1000 ký tự")]
        [Display(Name = "Cách khắc phục")]
        public string CachKhacPhuc { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí linh kiện phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Chi phí linh kiện")]
        public decimal ChiPhiLinhKien { get; set; }

        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí nhân công phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Chi phí nhân công")]
        public decimal ChiPhiNhanCong { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn kết quả")]
        [AllowedValues("Hoàn thành", "Không sửa được", ErrorMessage = "Kết quả không hợp lệ")]
        [Display(Name = "Kết quả")]
        public string KetQua { get; set; } = "Hoàn thành";
    }
}

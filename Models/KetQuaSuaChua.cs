// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: Model KetQuaSuaChua (Module 5 - Kết quả sửa chữa).
namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public static class KetQuaConst
    {
        public const string HoanThanh = "Hoàn thành";
        public const string KhongSuaDuoc = "Không sửa được";
    }

    public class KetQuaSuaChua
    {
        [Key]
        [Display(Name = "Mã kết quả")]
        public int MaKetQua { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn yêu cầu sửa chữa")]
        [Display(Name = "Mã yêu cầu")]
        public int MaYeuCau { get; set; }

        [ForeignKey(nameof(MaYeuCau))]
        public YeuCauSuaChua? YeuCauSuaChua { get; set; }

        [Required(ErrorMessage = "Nguyên nhân không được để trống")]
        [StringLength(1000, ErrorMessage = "Nguyên nhân tối đa 1000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Nguyên nhân")]
        public string NguyenNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cách khắc phục không được để trống")]
        [StringLength(1000, ErrorMessage = "Cách khắc phục tối đa 1000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Cách khắc phục")]
        public string CachKhacPhuc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chi phí linh kiện không được để trống")]
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí linh kiện phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        [Display(Name = "Chi phí linh kiện (VNĐ)")]
        public decimal ChiPhiLinhKien { get; set; }

        [Required(ErrorMessage = "Chi phí nhân công không được để trống")]
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Chi phí nhân công phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        [Display(Name = "Chi phí nhân công (VNĐ)")]
        public decimal ChiPhiNhanCong { get; set; }

        [NotMapped]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Display(Name = "Tổng chi phí (VNĐ)")]
        public decimal TongChiPhi => ChiPhiLinhKien + ChiPhiNhanCong;

        [Required(ErrorMessage = "Vui lòng chọn kết quả")]
        [StringLength(30)]
        [Display(Name = "Kết quả")]
        public string KetQua { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        [Display(Name = "Ngày cập nhật")]
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }
}

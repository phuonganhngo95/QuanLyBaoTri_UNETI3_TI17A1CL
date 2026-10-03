//Họ và tên : Đinh Xuân Hoàng
//Mã sinh viên : 23103100297
//Nội dung thực hiện : Module 2 - Model quản lý thiết bị

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class ThietBi
    {
        [Key]
        [Display(Name = "Mã thiết bị")]
        public int MaThietBi { get; set; }
        
        [Required(ErrorMessage = "Tên thiết bị không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên thiết bị tối đa 150 kí tự.")]
        [Display(Name = "Tên thiết bị")]
        public string TenThietBi { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn loại thiết bị.")]
        [Display(Name = "Loại thiết bị")]
        public int MaLoaiThietBi { get; set; }

        [Required(ErrorMessage = "Số seri không được để trống.")]
        [StringLength(100, ErrorMessage = "Số seri tối đa 100 kí tự.")]
        [Display(Name = "Số seri")]
        public string SoSeri { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Nhà sản xuất tối đa 100 ký tự.")]
        [Display(Name = "Nhà sản xuất")]
        public string? NhaSanXuat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày mua.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày mua")]
        public DateTime? NgayMua { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập hạn bảo hành.")]
        [DataType(DataType.Date)]
        [Display(Name = "Hạn bảo hành")]
        public DateTime? HanBaoHanh { get; set; }

        [Required(ErrorMessage = "Đơn vị quản lý không được để trống.")]
        [StringLength(150, ErrorMessage = "Đơn vị quản lý tối đa 150 ký tự.")]
        [Display(Name = "Đơn vị quản lý")]
        public string DonViQuanLy { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Vị trí láp đặt tối đa 200 ký tự.")]
        [Display(Name = "Vị trí lắp đặt")]
        public string? ViTriLapDat { get; set; }

        [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        [StringLength(30)]
        [RegularExpression(@"^(Đang sử dụng|Đang sửa chữa|Ngừng sử dụng|Đã thanh lý)$",
            ErrorMessage = "Trạng thái thiết bị không hợp lệ.")]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Đang sử dụng";

        [ForeignKey(nameof(MaLoaiThietBi))]
        [ValidateNever]
        public LoaiThietBi LoaiThietBi { get; set; } = null!;
        public ICollection<YeuCauSuaChua> YeuCauSuaChuas { get; set; } = new List<YeuCauSuaChua>();
    }
}
// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm NguoiYeuCau
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class NguoiYeuCau
    {
        [Key]
        public int MaNguoiYeuCau { get; set; }
        
        [Required(ErrorMessage = "Mã tài khoản là bắt buộc")]
        public int MaTaiKhoan { get; set; }

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = null!;

        [Required(ErrorMessage = "Đơn vị là bắt buộc")]
        [StringLength(150, ErrorMessage = "Đơn vị tối đa 150 ký tự")]
        [Display(Name = "Đơn vị trực thuộc")]
        public string DonVi { get; set; } = null!;

        [Display(Name = "Chức vụ")]
        public string? ChucVu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9}$",
        ErrorMessage = "Số điện thoại phải có đúng 10 chữ số và bắt đầu bằng số 0")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [Display(Name = "Địa chỉ Email")]
        public string? Email { get; set; }

        [Display(Name = "Vị trí làm việc")]
        public string? ViTriLamViec { get; set; }
        
        [Display(Name = "Trạng thái hoạt động")]
        public string TrangThai { get; set; } = "Hoạt động"; 
       
        [ForeignKey("MaTaiKhoan")]
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        
        public virtual ICollection<YeuCauSuaChua> YeuCauSuaChuas { get; set; } = new List<YeuCauSuaChua>();
    }
}
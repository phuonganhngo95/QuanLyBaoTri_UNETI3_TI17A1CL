//Họ và tên: Phạm Văn Tuấn
//Mã SV: 23103100250
//Nội dung: làm NguoiYeuCau
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class NguoiYeuCau
    {
        [Key]
        public int MaNguoiYeuCau { get; set; }
        
        public int MaTaiKhoan { get; set; }

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Đơn vị là bắt buộc")]
        public string DonVi { get; set; }

        public string ChucVu { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }

        public string ViTriLamViec { get; set; }
        
        public string TrangThai { get; set; }

        public virtual ICollection<YeuCauSuaChua> YeuCauSuaChuas { get; set; }
    }
}
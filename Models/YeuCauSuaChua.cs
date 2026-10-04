//Họ và tên: Phạm Văn Tuấn
//Mã SV: 23103100250
//Nội dung: làm YeuCauSuaChua
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class YeuCauSuaChua
    {
        [Key]
        public int MaYeuCau { get; set; }
        
        public int MaNguoiYeuCau { get; set; } 
        
        public int MaThietBi { get; set; } 

        public string LoaiYeuCau { get; set; } 
        
        [Required(ErrorMessage = "Mô tả sự cố là bắt buộc")]
        [MinLength(10, ErrorMessage = "Mô tả sự cố tối thiểu 10 ký tự")]
        public string MoTaSuCo { get; set; }
        
        public string MucDoUuTien { get; set; } 
        
        public DateTime NgayGui { get; set; }
        
        public string TrangThai { get; set; } 
        
        public DateTime? NgayXuLy { get; set; }
        
        public string NhanXetTiepNhan { get; set; }

        public virtual NguoiYeuCau NguoiYeuCau { get; set; }
        
        public virtual ThietBi ThietBi { get; set; }
        public virtual ICollection<LichSuaChua> LichSuaChuas { get; set; }
        public virtual KetQuaSuaChua KetQuaSuaChua { get; set; }
    }
}
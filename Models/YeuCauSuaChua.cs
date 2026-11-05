// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm YeuCauSuaChua 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class YeuCauSuaChua
    {
        [Key]
        public int MaYeuCau { get; set; }

        [Display(Name = "Người yêu cầu")]
        public int? MaNguoiYeuCau { get; set; }
        [Display(Name = "Tài khoản tạo yêu cầu")]
        public int? MaTaiKhoanTao { get; set; }

        [ForeignKey("MaTaiKhoanTao")]
        public virtual TaiKhoan? TaiKhoanTao { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thiết bị cần sửa chữa")]
        [Display(Name = "Thiết bị")]
        public int MaThietBi { get; set; } 

        [Required(ErrorMessage = "Vui lòng chọn loại yêu cầu")]
        [Display(Name = "Loại yêu cầu")]
        public string LoaiYeuCau { get; set; } = null!; 
        
        [Required(ErrorMessage = "Mô tả sự cố là bắt buộc")]
        [MinLength(10, ErrorMessage = "Mô tả sự cố phải có tối thiểu 10 ký tự")] 
        [Display(Name = "Mô tả sự cố")]
        public string MoTaSuCo { get; set; } = null!;
        
        [Required(ErrorMessage = "Vui lòng chọn mức độ ưu tiên")]
        [Display(Name = "Mức độ ưu tiên")]
        public string MucDoUuTien { get; set; } = null!; 
        
        [Display(Name = "Ngày gửi")]
        public DateTime NgayGui { get; set; }
        
        [Display(Name = "Trạng thái yêu cầu")]
        public string TrangThai { get; set; } = "Chờ tiếp nhận"; 
        
        [Display(Name = "Ngày xử lý")]
        public DateTime? NgayXuLy { get; set; } 

        [Display(Name = "Nhận xét tiếp nhận")]
        public string? NhanXetTiepNhan { get; set; } 

        [ForeignKey("MaNguoiYeuCau")]
        public virtual NguoiYeuCau? NguoiYeuCau { get; set; }

        [ForeignKey("MaThietBi")]
        public virtual ThietBi? ThietBi { get; set; }
        public virtual ICollection<LichSuaChua> LichSuaChuas { get; set; } = new List<LichSuaChua>();
        public virtual KetQuaSuaChua? KetQuaSuaChua { get; set; }
    }
}
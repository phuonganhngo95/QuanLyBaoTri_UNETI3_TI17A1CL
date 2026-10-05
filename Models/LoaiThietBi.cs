// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo model LoaiThietBi.cs
using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class LoaiThietBi
    {
        [Key]
        public int MaLoaiThietBi { get; set; }

        [Required(ErrorMessage = "Tên loại thiết bị không được để trống")]
        [StringLength(100,
            ErrorMessage = "Tên loại thiết bị không được vượt quá 100 ký tự")]
        public string TenLoaiThietBi { get; set; } = string.Empty;

        [StringLength(500,
            ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? MoTa { get; set; }

        [Range(1, 120,
            ErrorMessage = "Chu kỳ bảo trì phải từ 1 đến 120 tháng")]
        public int? ChuKyBaoTriThang { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "Hoạt động";

        public ICollection<ThietBi> ThietBis { get; set; }= new List<ThietBi>();
    }
}
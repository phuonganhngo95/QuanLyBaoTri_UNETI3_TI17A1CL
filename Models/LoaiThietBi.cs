using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class LoaiThietBi
    {
        [Key]
        public int MaLoaiThietBi { get; set; }

        [Required(ErrorMessage = "Tên loại thiết bị không được để trống")]
        public string TenLoaiThietBi { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Chu kỳ bảo trì phải lớn hơn 0")]
        public int? ChuKyBaoTriThang { get; set; }

        public bool TrangThai { get; set; } = true;
    }
}
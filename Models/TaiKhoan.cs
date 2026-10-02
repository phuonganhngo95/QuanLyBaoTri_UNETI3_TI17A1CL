// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo model TaiKhoan.cs

using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models
{
    public class TaiKhoan
    {
        [Key]
        public int MaTaiKhoan { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Tên đăng nhập phải từ 3 đến 50 ký tự")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Mật khẩu phải từ 6 đến 100 ký tự")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100,
            ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống")]
        [StringLength(150,
            ErrorMessage = "Email không được vượt quá 150 ký tự")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống")]
        [StringLength(50,
            ErrorMessage = "Vai trò không được vượt quá 50 ký tự")]
        public string VaiTro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "Hoạt động";

        // Quan hệ: TaiKhoan (1) - (0..1) NguoiYeuCau
        public NguoiYeuCau? NguoiYeuCau { get; set; }
    }
}
// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Bổ sung hồ sơ kỹ thuật viên phục vụ phân công lịch và kiểm soát tải công việc (Module 4).
using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Models;

/// <summary>Hồ sơ kỹ thuật viên được Điều phối dùng để phân công lịch sửa chữa.</summary>
public class KyThuatVien
{
    [Key]
    [Display(Name = "Mã kỹ thuật viên")]
    public int MaKyThuatVien { get; set; }

    [Display(Name = "Tài khoản đăng nhập")]
    public int MaTaiKhoan { get; set; }

    public TaiKhoan? TaiKhoan { get; set; }

    [Required(ErrorMessage = "Họ tên kỹ thuật viên không được để trống")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(200)]
    [Display(Name = "Chuyên môn")]
    public string? ChuyenMon { get; set; }

    [Required]
    [StringLength(20)]
    [AllowedValues("Hoạt động", "Ngừng hoạt động", ErrorMessage = "Trạng thái kỹ thuật viên không hợp lệ")]
    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "Hoạt động";

    public ICollection<LichSuaChua> LichSuaChuas { get; set; } = new List<LichSuaChua>();
}

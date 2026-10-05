namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class TaiCongViecKyThuatVienViewModel
    {
        public string TenKyThuatVien { get; set; } = string.Empty;
        public int SoCongViecDangXuLy { get; set; } // Số yêu cầu đang ở trạng thái 'Chờ sửa chữa'
        public bool VuotMucQuyDinh => SoCongViecDangXuLy >= 5; // Cảnh báo khi >= 5 công việc
    }
}

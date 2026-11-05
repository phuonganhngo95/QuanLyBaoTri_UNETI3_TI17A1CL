// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - ViewModel trang Tải công việc kỹ thuật viên và trang Thiết bị hỏng lặp lại (hai trang riêng).
namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class TaiKyThuatVienItem
    {
        public int MaKyThuatVien { get; set; }
        public string KyThuatVien { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string TrangThaiTaiKhoan { get; set; } = string.Empty;
        public int SoCongViecDangXuLy { get; set; }   // số yêu cầu đang ở trạng thái "Chờ sửa chữa"
        public int SoLichDaHoanThanh { get; set; }
        public DateTime? LichGanNhat { get; set; }
        public bool VuotMuc { get; set; }
    }

    public class ThietBiHongLapItem
    {
        public int MaThietBi { get; set; }
        public string TenThietBi { get; set; } = string.Empty;
        public string SoSeri { get; set; } = string.Empty;
        public string DonViQuanLy { get; set; } = string.Empty;
        public string TrangThaiThietBi { get; set; } = string.Empty;
        public int SoLanSuaChuaHoanThanh { get; set; }
        public bool CanhBao { get; set; }
    }

    /// <summary>Trang "Tải công việc kỹ thuật viên".</summary>
    public class TaiCongViecViewModel
    {
        public int NguongCongViec { get; set; }
        public List<TaiKyThuatVienItem> KyThuatViens { get; set; } = new();

        public int SoKyThuatVien => KyThuatViens.Count;
        public int SoKyThuatVienDayViec => KyThuatViens.Count(k => k.VuotMuc);
        public int TongCongViecDangXuLy => KyThuatViens.Sum(k => k.SoCongViecDangXuLy);
    }

    /// <summary>Trang "Thiết bị hỏng lặp lại".</summary>
    public class ThietBiHongLapViewModel
    {
        public int NguongSoLanHong { get; set; }
        public int SoThangXet { get; set; }
        public List<ThietBiHongLapItem> ThietBis { get; set; } = new();

        public int SoThietBiCanhBao => ThietBis.Count(t => t.CanhBao);
        public int SoLanNhieuNhat => ThietBis.Count == 0 ? 0 : ThietBis.Max(t => t.SoLanSuaChuaHoanThanh);
    }
}

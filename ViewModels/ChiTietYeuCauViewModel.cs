// Họ và tên: Ngô Phương Anh
// Mã sinh viên: 23103100014
// Nội dung thực hiện: Module 4 - Các ViewModel dùng chung: điều kiện tiếp nhận, lịch sử thiết bị,
// lịch/kết quả sửa chữa và cảnh báo thiết bị hỏng lặp lại.
namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class DieuKienTiepNhanItem
    {
        public string MoTa { get; set; } = string.Empty;
        public bool Dat { get; set; }
        public string? GhiChu { get; set; }
    }

    public class LichSuThietBiItem
    {
        public int MaYeuCau { get; set; }
        public DateTime NgayGui { get; set; }
        public string LoaiYeuCau { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string? NguyenNhan { get; set; }
        public string? KetQua { get; set; }
        public decimal? TongChiPhi { get; set; }
    }

    public class LichSuaChuaItem
    {
        public int MaLich { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string KyThuatVien { get; set; } = string.Empty;
        public string? DiaDiem { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    public class KetQuaSuaChuaItem
    {
        public string KetQua { get; set; } = string.Empty;
        public string NguyenNhan { get; set; } = string.Empty;
        public string CachKhacPhuc { get; set; } = string.Empty;
        public decimal ChiPhiLinhKien { get; set; }
        public decimal ChiPhiNhanCong { get; set; }
        public decimal TongChiPhi => ChiPhiLinhKien + ChiPhiNhanCong;
        public DateTime NgayCapNhat { get; set; }
    }

    /// <summary>Cảnh báo thiết bị hỏng lặp lại trong 12 tháng gần nhất.</summary>
    public class CanhBaoThietBiHongLap
    {
        public int MaThietBi { get; set; }
        public int SoLanSuaChuaHoanThanh { get; set; }
        public int Nguong { get; set; }
        public int SoThang { get; set; }
        public bool CanhBao { get; set; }
        public string? ThongBao { get; set; }
    }

    /// <summary>Cảnh báo tải công việc của một kỹ thuật viên (Module 5 gọi khi lập lịch).</summary>
    public class CanhBaoTaiKyThuatVien
    {
        public int MaKyThuatVien { get; set; }
        public string KyThuatVien { get; set; } = string.Empty;
        public int SoCongViecDangXuLy { get; set; }
        public int Nguong { get; set; }
        public bool VuotMuc { get; set; }
        public string? ThongBao { get; set; }
    }

    public class ChiTietYeuCauViewModel
    {
        // Yêu cầu
        public int MaYeuCau { get; set; }
        public string LoaiYeuCau { get; set; } = string.Empty;
        public string MoTaSuCo { get; set; } = string.Empty;
        public string MucDoUuTien { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public DateTime? NgayXuLy { get; set; }
        public string? NhanXetTiepNhan { get; set; }

        // Người yêu cầu
        public string HoTenNguoiYeuCau { get; set; } = string.Empty;
        public string DonVi { get; set; } = string.Empty;
        public string? ChucVu { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string TrangThaiNguoiYeuCau { get; set; } = string.Empty;

        // Thiết bị
        public int MaThietBi { get; set; }
        public string TenThietBi { get; set; } = string.Empty;
        public string SoSeri { get; set; } = string.Empty;
        public string TenLoaiThietBi { get; set; } = string.Empty;
        public string? NhaSanXuat { get; set; }
        public string DonViQuanLy { get; set; } = string.Empty;
        public string? ViTriLapDat { get; set; }
        public DateTime? NgayMua { get; set; }
        public DateTime? HanBaoHanh { get; set; }
        public string TrangThaiThietBi { get; set; } = string.Empty;
        public bool ConBaoHanh { get; set; }
        public int? SoNgayBaoHanhConLai { get; set; }

        // Lịch, kết quả, lịch sử
        public List<LichSuaChuaItem> CacLich { get; set; } = new();
        public KetQuaSuaChuaItem? KetQua { get; set; }
        public List<LichSuThietBiItem> LichSuThietBi { get; set; } = new();

        // Cảnh báo và thao tác được phép theo trạng thái
        public CanhBaoThietBiHongLap? CanhBaoHongLap { get; set; }
        public IReadOnlyList<string> TrangThaiKeTiep { get; set; } = Array.Empty<string>();
        public bool CoTheXetDuyet { get; set; }
        public bool CoTheLapLich { get; set; }
        public bool CoTheNhapKetQua { get; set; }

        // Tải công việc của các kỹ thuật viên: chỉ nạp khi yêu cầu sắp được lập lịch (CoTheLapLich)
        public TaiCongViecViewModel? TaiKyThuatVien { get; set; }
    }
}

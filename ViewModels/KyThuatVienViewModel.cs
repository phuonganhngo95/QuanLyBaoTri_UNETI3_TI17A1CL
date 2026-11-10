using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

public class KyThuatVienViewModel
{
    public KyThuatVien KyThuatVien { get; set; } = null!;
    public List<LichSuaChua> LichSuaChuas { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 6;
    public int TotalRecords { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalRecords / (double)PageSize);
    public int SoLichDangCho => LichSuaChuas.Count(l => l.TrangThai == "Đã lên lịch");
    public int SoLichCanXacNhan => LichSuaChuas.Count(l =>
        l.TrangThai == "Đã lên lịch" &&
        l.ThoiGianBatDau <= DateTime.Now &&
        l.YeuCauSuaChua?.TrangThai == "Chờ sửa chữa");
    public int SoLichDaHoanThanh => LichSuaChuas.Count(l => l.TrangThai == "Đã hoàn thành");
    public int TongLichDuocGiao => SoLichDangCho + SoLichDaHoanThanh;
}

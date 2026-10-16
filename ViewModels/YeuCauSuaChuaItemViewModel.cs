namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class YeuCauSuaChuaItemViewModel
    {
        public int MaYeuCau { get; set; }
        public string HoTenNguoiYeuCau { get; set; } = string.Empty;
        public string TenThietBi { get; set; } = string.Empty;
        public string TenLoaiThietBi { get; set; } = string.Empty;
        public string LoaiYeuCau { get; set; } = string.Empty;
        public string MucDoUuTien { get; set; } = string.Empty;
        public DateTime NgayGui { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public bool IsBaoHanhHopLe { get; set; }
        public int SoLanSuaTrong12Thang { get; set; } // Cảnh báo nếu hỏng lặp lại >= 3 lần trong 12 tháng
    }
}

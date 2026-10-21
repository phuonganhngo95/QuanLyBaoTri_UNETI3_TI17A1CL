namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class ThongKeViewModel
    {
        public List<ThongKeNhomViewModel> CacNhom { get; set; } = new();
        // Selected reporting year and available years for the year filter
        public int SelectedYear { get; set; }
        public List<int> AvailableYears { get; set; } = new();
        public int SoYeuCauDangXuLy { get; set; }
    }

    public class ThongKeNhomViewModel
    {
        public string TieuDe { get; set; } = string.Empty;
        public string TenCotGiaTri { get; set; } = "Số lượng";
        public string KieuGiaTri { get; set; } = "so";
        public List<ThongKeMucViewModel> DuLieu { get; set; } = new();
    }

    public class ThongKeMucViewModel
    {
        public string Nhan { get; set; } = string.Empty;
        public decimal GiaTri { get; set; }
    }
}

namespace QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels
{
    public class DashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public int TongLoaiThietBi { get; set; }
        public int TongThietBi { get; set; }
        public int ThietBiDangSuDung { get; set; }
        public int TongNguoiYeuCau { get; set; }
        public int TongYeuCau { get; set; }
        public int YeuCauChoTiepNhan { get; set; }
        public int YeuCauDaTiepNhan { get; set; }
        public int LichSapToi { get; set; }
        public int YeuCauHoanThanh { get; set; }
        public decimal ChiPhiThangNay { get; set; }

        public int SelectedYear { get; set; }
        public int SelectedMonth { get; set; }
        public List<int> AvailableYears { get; set; } = new();
        public List<string> AvailableRequestStatuses { get; set; } = new();
        public List<DashboardRequestStatusPeriodViewModel> RequestStatusPeriods { get; set; } = new();
        public List<DashboardRequestStatusViewModel> RequestStatuses { get; set; } = new();
        public string? SearchQuery { get; set; }
        public List<DashboardSearchResultViewModel> SearchResults { get; set; } = new();
        public int KtvTongLich { get; set; }
        public int KtvLichChoThucHien { get; set; }
        public int KtvKetQuaChoXacNhan { get; set; }
        public int KtvLichDaHoanThanh { get; set; }
        public List<DashboardTechnicianScheduleViewModel> KtvLichSapToi { get; set; } = new();
        public List<DashboardTechnicianActivityViewModel> KtvHoatDongGanDay { get; set; } = new();
    }

    public class DashboardTechnicianScheduleViewModel
    {
        public int MaLich { get; set; }
        public int MaYeuCau { get; set; }
        public string TenThietBi { get; set; } = string.Empty;
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string? DiaDiem { get; set; }
    }

    public class DashboardTechnicianActivityViewModel
    {
        public string TieuDe { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public DateTime ThoiGian { get; set; }
        public string Icon { get; set; } = "bi-clock-history";
        public int MaLich { get; set; }
        public int MaKetQua { get; set; }
        public int MaYeuCau { get; set; }
    }

    public class DashboardRequestStatusViewModel
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class DashboardRequestStatusPeriodViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class DashboardSearchResultViewModel
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }
}

using System.ComponentModel;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Enums
{
    public enum TrangThaiYeuCauSuaChua
    {
        [Description("Chờ tiếp nhận")]
        ChoTiepNhan,

        [Description("Đã tiếp nhận")]
        DaTiepNhan,

        [Description("Từ chối")]
        TuChoi,

        [Description("Chờ sửa chữa")]
        ChoSuaChua,

        [Description("Đã sửa chữa")]
        DaSuaChua,

        [Description("Hoàn thành")]
        HoanThanh,

        [Description("Không sửa được")]
        KhongSuaDuoc,

        [Description("Đã hủy")]
        DaHuy
    }
}

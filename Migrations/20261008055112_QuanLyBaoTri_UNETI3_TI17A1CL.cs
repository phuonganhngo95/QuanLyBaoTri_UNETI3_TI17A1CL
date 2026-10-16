using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Migrations
{
    /// <inheritdoc />
    public partial class QuanLyBaoTri_UNETI3_TI17A1CL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiThietBi",
                columns: table => new
                {
                    MaLoaiThietBi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiThietBi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChuKyBaoTriThang = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiThietBi", x => x.MaLoaiThietBi);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.MaTaiKhoan);
                });

            migrationBuilder.CreateTable(
                name: "ThietBi",
                columns: table => new
                {
                    MaThietBi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThietBi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MaLoaiThietBi = table.Column<int>(type: "int", nullable: false),
                    SoSeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NhaSanXuat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NgayMua = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanBaoHanh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DonViQuanLy = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ViTriLapDat = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MoTaThongSo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThietBi", x => x.MaThietBi);
                    table.ForeignKey(
                        name: "FK_ThietBi_LoaiThietBi_MaLoaiThietBi",
                        column: x => x.MaLoaiThietBi,
                        principalTable: "LoaiThietBi",
                        principalColumn: "MaLoaiThietBi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NguoiYeuCau",
                columns: table => new
                {
                    MaNguoiYeuCau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DonVi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ViTriLamViec = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiYeuCau", x => x.MaNguoiYeuCau);
                    table.ForeignKey(
                        name: "FK_NguoiYeuCau_TaiKhoan_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "YeuCauSuaChua",
                columns: table => new
                {
                    MaYeuCau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNguoiYeuCau = table.Column<int>(type: "int", nullable: false),
                    MaThietBi = table.Column<int>(type: "int", nullable: false),
                    LoaiYeuCau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTaSuCo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MucDoUuTien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayXuLy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NhanXetTiepNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThietBiMaThietBi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YeuCauSuaChua", x => x.MaYeuCau);
                    table.ForeignKey(
                        name: "FK_YeuCauSuaChua_NguoiYeuCau_MaNguoiYeuCau",
                        column: x => x.MaNguoiYeuCau,
                        principalTable: "NguoiYeuCau",
                        principalColumn: "MaNguoiYeuCau",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YeuCauSuaChua_ThietBi_MaThietBi",
                        column: x => x.MaThietBi,
                        principalTable: "ThietBi",
                        principalColumn: "MaThietBi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YeuCauSuaChua_ThietBi_ThietBiMaThietBi",
                        column: x => x.ThietBiMaThietBi,
                        principalTable: "ThietBi",
                        principalColumn: "MaThietBi");
                });

            migrationBuilder.CreateTable(
                name: "KetQuaSuaChua",
                columns: table => new
                {
                    MaKetQua = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaYeuCau = table.Column<int>(type: "int", nullable: false),
                    NguyenNhan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CachKhacPhuc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ChiPhiLinhKien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChiPhiNhanCong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KetQua = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaSuaChua", x => x.MaKetQua);
                    table.CheckConstraint("CK_KetQuaSuaChua_ChiPhi", "[ChiPhiLinhKien] >= 0 AND [ChiPhiNhanCong] >= 0");
                    table.CheckConstraint("CK_KetQuaSuaChua_KetQua", "[KetQua] IN (N'Hoàn thành', N'Không sửa được')");
                    table.ForeignKey(
                        name: "FK_KetQuaSuaChua_YeuCauSuaChua_MaYeuCau",
                        column: x => x.MaYeuCau,
                        principalTable: "YeuCauSuaChua",
                        principalColumn: "MaYeuCau",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuaChua",
                columns: table => new
                {
                    MaLich = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaYeuCau = table.Column<int>(type: "int", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KyThuatVien = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaDiem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuaChua", x => x.MaLich);
                    table.CheckConstraint("CK_LichSuaChua_ThoiGian", "[ThoiGianKetThuc] > [ThoiGianBatDau]");
                    table.CheckConstraint("CK_LichSuaChua_TrangThai", "[TrangThai] IN (N'Đã lên lịch', N'Đã hoàn thành', N'Đã hủy')");
                    table.ForeignKey(
                        name: "FK_LichSuaChua_YeuCauSuaChua_MaYeuCau",
                        column: x => x.MaYeuCau,
                        principalTable: "YeuCauSuaChua",
                        principalColumn: "MaYeuCau",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "LoaiThietBi",
                columns: new[] { "MaLoaiThietBi", "ChuKyBaoTriThang", "MoTa", "TenLoaiThietBi", "TrangThai" },
                values: new object[,]
                {
                    { 1, 6, "Máy tính để bàn và laptop", "Máy tính", "Đang sử dụng" },
                    { 2, 6, "Máy in, máy photocopy", "Máy in", "Đang sử dụng" },
                    { 3, 12, "Điều hòa nhiệt độ", "Điều hòa", "Đang sử dụng" },
                    { 4, 12, "Máy chiếu phòng học, phòng họp", "Máy chiếu", "Đang sử dụng" },
                    { 5, 12, "Switch, router, access point", "Thiết bị mạng", "Đang sử dụng" }
                });

            migrationBuilder.InsertData(
                table: "TaiKhoan",
                columns: new[] { "MaTaiKhoan", "Email", "HoTen", "MatKhau", "TenDangNhap", "TrangThai", "VaiTro" },
                values: new object[,]
                {
                    { 1, "admin@uneti.edu.vn", "Quản trị hệ thống", "123456", "admin", "Hoạt động", "Admin" },
                    { 2, "dieuphoi1@uneti.edu.vn", "Nguyễn Minh Khôi", "123456", "dieuphoi1", "Hoạt động", "Điều phối kỹ thuật" },
                    { 3, "dieuphoi2@uneti.edu.vn", "Trần Thu Hương", "123456", "dieuphoi2", "Hoạt động", "Điều phối kỹ thuật" },
                    { 4, "user01@uneti.edu.vn", "Nguyễn Văn An", "123456", "user01", "Hoạt động", "Người dùng" },
                    { 5, "user02@uneti.edu.vn", "Trần Thị Bình", "123456", "user02", "Hoạt động", "Người dùng" },
                    { 6, "user03@uneti.edu.vn", "Lê Văn Cường", "123456", "user03", "Hoạt động", "Người dùng" },
                    { 7, "user04@uneti.edu.vn", "Phạm Thị Dung", "123456", "user04", "Hoạt động", "Người dùng" },
                    { 8, "user05@uneti.edu.vn", "Hoàng Văn Em", "123456", "user05", "Hoạt động", "Người dùng" },
                    { 9, "user06@uneti.edu.vn", "Vũ Thị Phương", "123456", "user06", "Hoạt động", "Người dùng" },
                    { 10, "user07@uneti.edu.vn", "Đặng Văn Giang", "123456", "user07", "Hoạt động", "Người dùng" },
                    { 11, "user08@uneti.edu.vn", "Bùi Thị Hà", "123456", "user08", "Hoạt động", "Người dùng" },
                    { 12, "user09@uneti.edu.vn", "Ngô Văn Hải", "123456", "user09", "Hoạt động", "Người dùng" },
                    { 13, "user10@uneti.edu.vn", "Đỗ Thị Lan", "123456", "user10", "Hoạt động", "Người dùng" },
                    { 14, "user11@uneti.edu.vn", "Dương Văn Khoa", "123456", "user11", "Hoạt động", "Người dùng" },
                    { 15, "user12@uneti.edu.vn", "Lý Thị Mai", "123456", "user12", "Hoạt động", "Người dùng" },
                    { 16, "user13@uneti.edu.vn", "Phan Văn Nam", "123456", "user13", "Hoạt động", "Người dùng" },
                    { 17, "user14@uneti.edu.vn", "Võ Thị Oanh", "123456", "user14", "Hoạt động", "Người dùng" },
                    { 18, "user15@uneti.edu.vn", "Trịnh Văn Phúc", "123456", "user15", "Hoạt động", "Người dùng" },
                    { 19, "user16@uneti.edu.vn", "Đinh Thị Quyên", "123456", "user16", "Hoạt động", "Người dùng" },
                    { 20, "user17@uneti.edu.vn", "Mai Văn Sơn", "123456", "user17", "Hoạt động", "Người dùng" },
                    { 21, "user18@uneti.edu.vn", "Tô Thị Thảo", "123456", "user18", "Hoạt động", "Người dùng" },
                    { 22, "user19@uneti.edu.vn", "Lương Văn Tuấn", "123456", "user19", "Hoạt động", "Người dùng" },
                    { 23, "user20@uneti.edu.vn", "Hồ Thị Yến", "123456", "user20", "Bị khóa", "Người dùng" }
                });

            migrationBuilder.InsertData(
                table: "NguoiYeuCau",
                columns: new[] { "MaNguoiYeuCau", "ChucVu", "DonVi", "Email", "HoTen", "MaTaiKhoan", "SoDienThoai", "TrangThai", "ViTriLamViec" },
                values: new object[,]
                {
                    { 1, "Giảng viên", "Khoa Công nghệ thông tin", "user01@uneti.edu.vn", "Nguyễn Văn An", 4, "0912345000", "Hoạt động", "Phòng 201" },
                    { 2, "Chuyên viên", "Khoa Công nghệ thông tin", "user02@uneti.edu.vn", "Trần Thị Bình", 5, "0912345001", "Hoạt động", "Phòng 202" },
                    { 3, "Trưởng bộ môn", "Khoa Công nghệ thông tin", "user03@uneti.edu.vn", "Lê Văn Cường", 6, "0912345002", "Hoạt động", "Phòng 203" },
                    { 4, "Nhân viên", "Khoa Công nghệ thông tin", "user04@uneti.edu.vn", "Phạm Thị Dung", 7, "0912345003", "Hoạt động", "Phòng 204" },
                    { 5, "Giảng viên", "Phòng Hành chính", "user05@uneti.edu.vn", "Hoàng Văn Em", 8, "0912345004", "Hoạt động", "Phòng 205" },
                    { 6, "Chuyên viên", "Phòng Hành chính", "user06@uneti.edu.vn", "Vũ Thị Phương", 9, "0912345005", "Hoạt động", "Phòng 206" },
                    { 7, "Trưởng bộ môn", "Phòng Hành chính", "user07@uneti.edu.vn", "Đặng Văn Giang", 10, "0912345006", "Hoạt động", "Phòng 207" },
                    { 8, "Nhân viên", "Phòng Hành chính", "user08@uneti.edu.vn", "Bùi Thị Hà", 11, "0912345007", "Hoạt động", "Phòng 208" },
                    { 9, "Giảng viên", "Phòng Đào tạo", "user09@uneti.edu.vn", "Ngô Văn Hải", 12, "0912345008", "Hoạt động", "Phòng 209" },
                    { 10, "Chuyên viên", "Phòng Đào tạo", "user10@uneti.edu.vn", "Đỗ Thị Lan", 13, "0912345009", "Hoạt động", "Phòng 210" },
                    { 11, "Trưởng bộ môn", "Phòng Đào tạo", "user11@uneti.edu.vn", "Dương Văn Khoa", 14, "0912345010", "Hoạt động", "Phòng 211" },
                    { 12, "Nhân viên", "Phòng Đào tạo", "user12@uneti.edu.vn", "Lý Thị Mai", 15, "0912345011", "Hoạt động", "Phòng 212" },
                    { 13, "Giảng viên", "Khoa Điện - Điện tử", "user13@uneti.edu.vn", "Phan Văn Nam", 16, "0912345012", "Hoạt động", "Phòng 213" },
                    { 14, "Chuyên viên", "Khoa Điện - Điện tử", "user14@uneti.edu.vn", "Võ Thị Oanh", 17, "0912345013", "Hoạt động", "Phòng 214" },
                    { 15, "Trưởng bộ môn", "Khoa Điện - Điện tử", "user15@uneti.edu.vn", "Trịnh Văn Phúc", 18, "0912345014", "Hoạt động", "Phòng 215" },
                    { 16, "Nhân viên", "Khoa Điện - Điện tử", "user16@uneti.edu.vn", "Đinh Thị Quyên", 19, "0912345015", "Hoạt động", "Phòng 216" },
                    { 17, "Giảng viên", "Phòng Kế toán", "user17@uneti.edu.vn", "Mai Văn Sơn", 20, "0912345016", "Hoạt động", "Phòng 217" },
                    { 18, "Chuyên viên", "Phòng Kế toán", "user18@uneti.edu.vn", "Tô Thị Thảo", 21, "0912345017", "Hoạt động", "Phòng 218" },
                    { 19, "Trưởng bộ môn", "Phòng Kế toán", "user19@uneti.edu.vn", "Lương Văn Tuấn", 22, "0912345018", "Hoạt động", "Phòng 219" },
                    { 20, "Nhân viên", "Phòng Kế toán", "user20@uneti.edu.vn", "Hồ Thị Yến", 23, "0912345019", "Ngừng hoạt động", "Phòng 220" }
                });

            migrationBuilder.InsertData(
                table: "ThietBi",
                columns: new[] { "MaThietBi", "DonViQuanLy", "GhiChu", "HanBaoHanh", "MaLoaiThietBi", "MoTaThongSo", "NgayMua", "NhaSanXuat", "SoSeri", "TenThietBi", "TrangThai", "ViTriLapDat" },
                values: new object[,]
                {
                    { 1, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i5-10500, RAM 8GB DDR4, SSD 256GB, Windows 11 Pro, cổng HDMI và DisplayPort", new DateTime(2025, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dell", "SN-0001", "Máy tính Dell OptiPlex 3080", "Đang sử dụng", "Phòng 101" },
                    { 2, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i5-1135G7, RAM 8GB, SSD 512GB, màn hình 15.6 inch Full HD, pin 3 cell", new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "HP", "SN-0002", "Laptop HP ProBook 450", "Đang sử dụng", "Phòng 102" },
                    { 3, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i3-10100, RAM 8GB DDR4, ổ cứng HDD 1TB, Windows 10 Pro, 6 cổng USB", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lenovo", "SN-0003", "Máy tính Lenovo ThinkCentre M70", "Đang sử dụng", "Phòng 103" },
                    { 4, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i7-1165G7, RAM 16GB, SSD 512GB, màn hình 14 inch Full HD, cảm biến vân tay", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dell", "SN-0004", "Laptop Dell Latitude 5420", "Đang sử dụng", "Phòng 104" },
                    { 5, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i5-11400, RAM 16GB DDR4, SSD 512GB, Windows 11 Pro, Wi-Fi tích hợp", new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Asus", "SN-0005", "Máy tính Asus ExpertCenter D500", "Đang sử dụng", "Phòng 105" },
                    { 6, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "CPU Intel Core i3-1115G4, RAM 8GB, SSD 256GB, màn hình 15.6 inch, trọng lượng khoảng 1,8 kg", new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Acer", "SN-0006", "Laptop Acer TravelMate P2", "Đang sử dụng", "Phòng 106" },
                    { 7, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "In laser đen trắng khổ A4, tốc độ 38 trang/phút, in 2 mặt tự động, kết nối USB và mạng LAN, độ phân giải 1200 dpi", new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "HP", "SN-0007", "Máy in HP LaserJet Pro M404dn", "Đang sử dụng", "Phòng 107" },
                    { 8, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "In laser đen trắng khổ A4, tốc độ 18 trang/phút, kết nối USB 2.0, sử dụng hộp mực Canon 325", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Canon", "SN-0008", "Máy in Canon LBP6030", "Đang sử dụng", "Phòng 108" },
                    { 9, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "In laser đen trắng khổ A4, tốc độ 30 trang/phút, in 2 mặt tự động, kết nối USB, hộp mực TN-2385", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Brother", "SN-0009", "Máy in Brother HL-L2321D", "Đang sử dụng", "Phòng 109" },
                    { 10, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "In phun màu đa năng (in, scan, copy), bình mực liên tục, kết nối USB và Wi-Fi, khổ A4", new DateTime(2024, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Epson", "SN-0010", "Máy in Epson L3250", "Đang sử dụng", "Phòng 110" },
                    { 11, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Photocopy đen trắng khổ A3/A4, tốc độ 20 bản/phút, độ phân giải 600 dpi, bộ nhớ 1GB, khay giấy 250 tờ", new DateTime(2023, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ricoh", "SN-0011", "Máy photocopy Ricoh MP 2014", "Đang sử dụng", "Phòng 111" },
                    { 12, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "In laser đen trắng khổ A4, tốc độ 30 trang/phút, in 2 mặt tự động, kết nối USB", new DateTime(2023, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "HP", "SN-0012", "Máy in HP LaserJet M211d", "Đang sử dụng", "Phòng 112" },
                    { 13, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h (1,5 HP), gas R32, phù hợp phòng 15-20 m2", new DateTime(2023, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Daikin", "SN-0013", "Điều hòa Daikin FTKC35", "Đang sử dụng", "Phòng 113" },
                    { 14, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều, công suất 12.000 BTU/h, gas R32, điều khiển từ xa, chế độ làm lạnh nhanh", new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Panasonic", "SN-0014", "Điều hòa Panasonic N12", "Đang sử dụng", "Phòng 114" },
                    { 15, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h, gas R32, chế độ ngủ đêm, lọc bụi mịn", new DateTime(2023, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "LG", "SN-0015", "Điều hòa LG V13ENS", "Đang sử dụng", "Phòng 115" },
                    { 16, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều, công suất 9.000 BTU/h (1 HP), gas R32, phù hợp phòng dưới 15 m2", new DateTime(2023, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mitsubishi", "SN-0016", "Điều hòa Mitsubishi MS-HL25", "Đang sử dụng", "Phòng 116" },
                    { 17, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h, gas R32, dàn tản nhiệt chống ăn mòn", new DateTime(2022, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Samsung", "SN-0017", "Điều hòa Samsung AR12", "Đang sử dụng", "Phòng 117" },
                    { 18, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Điều hòa 1 chiều, công suất 9.000 BTU/h (1 HP), gas R32, điều khiển từ xa, hẹn giờ bật tắt", new DateTime(2022, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Toshiba", "SN-0018", "Điều hòa Toshiba RAS-H10", "Đang sử dụng", "Phòng 118" },
                    { 19, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ 3LCD, độ sáng 3.600 lumens, độ phân giải XGA 1024x768, cổng HDMI và VGA, tuổi thọ đèn khoảng 6.000 giờ", new DateTime(2022, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Epson", "SN-0019", "Máy chiếu Epson EB-X06", "Đang sửa chữa", "Phòng 119" },
                    { 20, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ 3LCD, độ sáng 2.800 lumens, độ phân giải XGA, cổng HDMI và VGA, tuổi thọ đèn tới 6.000 giờ", new DateTime(2022, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sony", "SN-0020", "Máy chiếu Sony VPL-DX221", "Đang sửa chữa", "Phòng 120" },
                    { 21, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ 3LCD, độ sáng 4.100 lumens, độ phân giải XGA, cổng HDMI, VGA và LAN", new DateTime(2022, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Panasonic", "SN-0021", "Máy chiếu Panasonic PT-LB426", "Đang sửa chữa", "Phòng 121" },
                    { 22, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ DLP, độ sáng 3.600 lumens, độ phân giải SVGA 800x600, cổng HDMI và VGA", new DateTime(2022, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "ViewSonic", "SN-0022", "Máy chiếu ViewSonic PA503S", "Đang sửa chữa", "Phòng 122" },
                    { 23, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ DLP, độ sáng 3.800 lumens, độ phân giải XGA, cổng HDMI và VGA", new DateTime(2022, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Optoma", "SN-0023", "Máy chiếu Optoma X371", "Đang sửa chữa", "Phòng 123" },
                    { 24, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Công nghệ DLP, độ sáng 3.600 lumens, độ phân giải XGA, cổng HDMI và VGA, loa tích hợp 10W", new DateTime(2022, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "BenQ", "SN-0024", "Máy chiếu BenQ MX550", "Đang sửa chữa", "Phòng 124" },
                    { 25, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Switch quản lý Layer 3, 24 cổng Gigabit RJ45, 2 cổng combo và 2 cổng SFP, lắp tủ rack 19 inch", new DateTime(2022, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cisco", "SN-0025", "Switch Cisco SG350-28", "Đang sửa chữa", "Phòng 125" },
                    { 26, "Khoa Công nghệ thông tin", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Router VPN Gigabit đa WAN (tối đa 4 WAN), cân bằng tải, 5 cổng Gigabit, hỗ trợ quản lý Omada", new DateTime(2022, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "TP-Link", "SN-0026", "Router TP-Link ER605", "Đang sửa chữa", "Phòng 126" },
                    { 27, "Phòng Hành chính", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2022, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Access Point Wi-Fi 6 băng tần kép 2.4GHz và 5GHz, cấp nguồn PoE, quản lý bằng UniFi, gắn trần hoặc tường", new DateTime(2021, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ubiquiti", "SN-0027", "Access Point Ubiquiti U6", "Đang sửa chữa", "Phòng 127" },
                    { 28, "Phòng Đào tạo", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Switch Smart Managed 24 cổng Gigabit và 4 cổng SFP, hỗ trợ VLAN và QoS, lắp tủ rack 19 inch", new DateTime(2021, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "D-Link", "SN-0028", "Switch D-Link DGS-1210", "Đã thanh lý", "Phòng 128" },
                    { 29, "Khoa Điện - Điện tử", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2022, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Router 10 cổng Gigabit Ethernet, 1 cổng SFP+ 10Gbps, CPU 4 nhân 1,4GHz, RAM 1GB, hệ điều hành RouterOS", new DateTime(2021, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mikrotik", "SN-0029", "Router Mikrotik RB4011", "Ngừng sử dụng", "Phòng 129" },
                    { 30, "Phòng Kế toán", "Thiết bị cấp phát theo kế hoạch năm", new DateTime(2023, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Access Point Wi-Fi AC1750 băng tần kép, 3 ăng-ten, cấp nguồn PoE 802.3at, quản lý tập trung bằng Omada", new DateTime(2021, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "TP-Link", "SN-0030", "Access Point TP-Link EAP245", "Ngừng sử dụng", "Phòng 130" }
                });

            migrationBuilder.InsertData(
                table: "YeuCauSuaChua",
                columns: new[] { "MaYeuCau", "LoaiYeuCau", "MaNguoiYeuCau", "MaThietBi", "MoTaSuCo", "MucDoUuTien", "NgayGui", "NgayXuLy", "NhanXetTiepNhan", "ThietBiMaThietBi", "TrangThai" },
                values: new object[,]
                {
                    { 1, "Bảo hành", 1, 1, "Máy không khởi động được, đèn nguồn không sáng.", "Trung bình", new DateTime(2026, 2, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 2, "Bảo trì định kỳ", 2, 1, "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Khẩn cấp", new DateTime(2026, 5, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 3, "Sửa chữa", 3, 1, "Màn hình bị nhấp nháy và xuất hiện sọc ngang.", "Cao", new DateTime(2026, 8, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 4, "Bảo hành", 5, 2, "Máy không khởi động được, đèn nguồn không sáng.", "Thấp", new DateTime(2025, 12, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 5, "Sửa chữa", 10, 3, "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Cao", new DateTime(2026, 1, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 6, "Bảo trì định kỳ", 3, 6, "Màn hình bị nhấp nháy và xuất hiện sọc ngang.", "Trung bình", new DateTime(2026, 3, 17, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 18, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 7, "Sửa chữa", 1, 11, "Máy in bị kẹt giấy liên tục, bản in mờ.", "Khẩn cấp", new DateTime(2026, 6, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 8, "Bảo trì định kỳ", 18, 15, "Điều hòa bị chảy nước ở dàn lạnh.", "Thấp", new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Hoàn thành" },
                    { 9, "Sửa chữa", 15, 29, "Thiết bị nóng bất thường và tự khởi động lại.", "Khẩn cấp", new DateTime(2026, 6, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Không sửa được" },
                    { 10, "Bảo trì định kỳ", 17, 30, "Thiết bị mạng mất kết nối liên tục.", "Cao", new DateTime(2026, 7, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Không sửa được" },
                    { 11, "Sửa chữa", 14, 19, "Máy chiếu tự tắt sau vài phút sử dụng.", "Khẩn cấp", new DateTime(2026, 9, 18, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 12, "Bảo trì định kỳ", 19, 20, "Máy chiếu không nhận tín hiệu HDMI.", "Cao", new DateTime(2026, 9, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 13, "Sửa chữa", 1, 21, "Máy chiếu hình ảnh bị mờ, màu sắc sai lệch.", "Cao", new DateTime(2026, 9, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 14, "Bảo trì định kỳ", 6, 22, "Máy chiếu tự tắt sau vài phút sử dụng.", "Trung bình", new DateTime(2026, 9, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 15, "Sửa chữa", 11, 23, "Máy chiếu không nhận tín hiệu HDMI.", "Thấp", new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 23, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 16, "Bảo trì định kỳ", 13, 24, "Máy chiếu hình ảnh bị mờ, màu sắc sai lệch.", "Khẩn cấp", new DateTime(2026, 9, 23, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 24, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Chờ sửa chữa" },
                    { 17, "Sửa chữa", 18, 25, "Đèn báo lỗi nhấp nháy, tốc độ mạng rất chậm.", "Cao", new DateTime(2026, 9, 13, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã sửa chữa" },
                    { 18, "Bảo trì định kỳ", 3, 26, "Thiết bị nóng bất thường và tự khởi động lại.", "Trung bình", new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã sửa chữa" },
                    { 19, "Sửa chữa", 5, 27, "Thiết bị mạng mất kết nối liên tục.", "Khẩn cấp", new DateTime(2026, 9, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 16, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã sửa chữa" },
                    { 20, "Bảo trì định kỳ", 14, 4, "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Cao", new DateTime(2026, 9, 24, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã tiếp nhận" },
                    { 21, "Sửa chữa", 19, 5, "Màn hình bị nhấp nháy và xuất hiện sọc ngang.", "Trung bình", new DateTime(2026, 9, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 26, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã tiếp nhận" },
                    { 22, "Bảo hành", 1, 6, "Máy không khởi động được, đèn nguồn không sáng.", "Khẩn cấp", new DateTime(2026, 9, 26, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 27, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã tiếp nhận" },
                    { 23, "Sửa chữa", 6, 7, "Máy in không nhận lệnh in từ máy tính.", "Thấp", new DateTime(2026, 9, 27, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 28, 9, 0, 0, 0, DateTimeKind.Unspecified), "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.", null, "Đã tiếp nhận" },
                    { 24, "Bảo trì định kỳ", 11, 8, "Hộp mực báo lỗi và bản in có vệt đen.", "Khẩn cấp", new DateTime(2026, 10, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 25, "Bảo hành", 13, 9, "Máy in bị kẹt giấy liên tục, bản in mờ.", "Khẩn cấp", new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 26, "Bảo trì định kỳ", 18, 10, "Máy in không nhận lệnh in từ máy tính.", "Cao", new DateTime(2026, 9, 30, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 27, "Sửa chữa", 3, 11, "Hộp mực báo lỗi và bản in có vệt đen.", "Trung bình", new DateTime(2026, 9, 29, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 28, "Bảo trì định kỳ", 5, 12, "Máy in bị kẹt giấy liên tục, bản in mờ.", "Thấp", new DateTime(2026, 9, 28, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 29, "Sửa chữa", 10, 13, "Điều hòa bị chảy nước ở dàn lạnh.", "Cao", new DateTime(2026, 9, 27, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Chờ tiếp nhận" },
                    { 30, "Bảo trì định kỳ", 15, 14, "Điều hòa không nhận lệnh từ điều khiển.", "Thấp", new DateTime(2026, 8, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 31, "Sửa chữa", 5, 17, "Điều hòa chạy nhưng không mát, có tiếng ồn lạ.", "Trung bình", new DateTime(2026, 8, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 32, "Bảo trì định kỳ", 18, 15, "Điều hòa bị chảy nước ở dàn lạnh.", "Trung bình", new DateTime(2026, 8, 17, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 18, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 33, "Sửa chữa", 11, 18, "Điều hòa không nhận lệnh từ điều khiển.", "Thấp", new DateTime(2026, 8, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 34, "Bảo trì định kỳ", 1, 16, "Điều hòa chạy nhưng không mát, có tiếng ồn lạ.", "Cao", new DateTime(2026, 8, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 35, "Sửa chữa", 14, 14, "Điều hòa bị chảy nước ở dàn lạnh.", "Cao", new DateTime(2026, 8, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 36, "Bảo trì định kỳ", 7, 17, "Điều hòa không nhận lệnh từ điều khiển.", "Trung bình", new DateTime(2026, 8, 23, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 24, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 37, "Sửa chữa", 17, 15, "Điều hòa chạy nhưng không mát, có tiếng ồn lạ.", "Thấp", new DateTime(2026, 8, 28, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 38, "Bảo trì định kỳ", 10, 18, "Điều hòa bị chảy nước ở dàn lạnh.", "Thấp", new DateTime(2026, 8, 26, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 27, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 39, "Sửa chữa", 3, 16, "Điều hòa không nhận lệnh từ điều khiển.", "Trung bình", new DateTime(2026, 8, 31, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 40, "Bảo hành", 5, 2, "Máy không khởi động được, đèn nguồn không sáng.", "Cao", new DateTime(2026, 8, 29, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 30, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 41, "Sửa chữa", 10, 3, "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Cao", new DateTime(2026, 9, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 42, "Bảo trì định kỳ", 11, 3, "Màn hình bị nhấp nháy và xuất hiện sọc ngang.", "Trung bình", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 43, "Bảo hành", 5, 2, "Máy không khởi động được, đèn nguồn không sáng.", "Thấp", new DateTime(2026, 9, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" },
                    { 44, "Bảo trì định kỳ", 2, 1, "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Thấp", new DateTime(2026, 9, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.", null, "Từ chối" },
                    { 45, "Sửa chữa", 3, 1, "Màn hình bị nhấp nháy và xuất hiện sọc ngang.", "Trung bình", new DateTime(2026, 9, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Đã hủy" }
                });

            migrationBuilder.InsertData(
                table: "KetQuaSuaChua",
                columns: new[] { "MaKetQua", "CachKhacPhuc", "ChiPhiLinhKien", "ChiPhiNhanCong", "KetQua", "MaYeuCau", "NgayCapNhat", "NguyenNhan" },
                values: new object[,]
                {
                    { 1, "Thay nguồn mới", 150000m, 100000m, "Hoàn thành", 1, new DateTime(2026, 2, 7, 12, 0, 0, 0, DateTimeKind.Unspecified), "Hỏng nguồn" },
                    { 2, "Vệ sinh và cắm lại cáp", 300000m, 150000m, "Hoàn thành", 2, new DateTime(2026, 5, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), "Lỏng cáp kết nối" },
                    { 3, "Vệ sinh, tra keo tản nhiệt", 450000m, 200000m, "Hoàn thành", 3, new DateTime(2026, 8, 6, 18, 0, 0, 0, DateTimeKind.Unspecified), "Bám bụi, quá nhiệt" },
                    { 4, "Thay linh kiện hỏng", 600000m, 100000m, "Hoàn thành", 4, new DateTime(2025, 12, 9, 12, 0, 0, 0, DateTimeKind.Unspecified), "Hỏng linh kiện điện tử" },
                    { 5, "Cài đặt lại phần mềm", 750000m, 150000m, "Hoàn thành", 5, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), "Lỗi phần mềm / firmware" },
                    { 6, "Thay nguồn mới", 150000m, 200000m, "Hoàn thành", 6, new DateTime(2026, 3, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), "Hỏng nguồn" },
                    { 7, "Vệ sinh và cắm lại cáp", 300000m, 100000m, "Hoàn thành", 7, new DateTime(2026, 6, 7, 12, 0, 0, 0, DateTimeKind.Unspecified), "Lỏng cáp kết nối" },
                    { 8, "Vệ sinh, tra keo tản nhiệt", 450000m, 150000m, "Hoàn thành", 8, new DateTime(2026, 7, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), "Bám bụi, quá nhiệt" },
                    { 9, "Đề xuất ngừng sử dụng và làm thủ tục thanh lý", 0m, 100000m, "Không sửa được", 9, new DateTime(2026, 6, 17, 18, 0, 0, 0, DateTimeKind.Unspecified), "Linh kiện chính hỏng nặng, không còn linh kiện thay thế" },
                    { 10, "Đề xuất ngừng sử dụng và làm thủ tục thanh lý", 0m, 100000m, "Không sửa được", 10, new DateTime(2026, 7, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), "Linh kiện chính hỏng nặng, không còn linh kiện thay thế" }
                });

            migrationBuilder.InsertData(
                table: "LichSuaChua",
                columns: new[] { "MaLich", "DiaDiem", "GhiChu", "KyThuatVien", "MaYeuCau", "ThoiGianBatDau", "ThoiGianKetThuc", "TrangThai" },
                values: new object[,]
                {
                    { 1, "Phòng 101", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 1, new DateTime(2026, 2, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 2, "Phòng 101", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Trần Quang Minh", 2, new DateTime(2026, 5, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 3, "Phòng 101", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Lê Thị Hạnh", 3, new DateTime(2026, 8, 6, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 6, 17, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 4, "Phòng 102", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Phạm Đức Anh", 4, new DateTime(2025, 12, 9, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 9, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 5, "Phòng 103", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 5, new DateTime(2026, 1, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 6, "Phòng 106", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Trần Quang Minh", 6, new DateTime(2026, 3, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 19, 17, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 7, "Phòng 111", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Lê Thị Hạnh", 7, new DateTime(2026, 6, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 8, "Phòng 115", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Phạm Đức Anh", 8, new DateTime(2026, 7, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 7, 14, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 9, "Phòng 129", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Trần Quang Minh", 9, new DateTime(2026, 6, 17, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 17, 17, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 10, "Phòng 130", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Lê Thị Hạnh", 10, new DateTime(2026, 7, 22, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 22, 17, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 11, "Phòng 119", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 11, new DateTime(2026, 10, 4, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 4, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 12, "Phòng 120", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 12, new DateTime(2026, 10, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 13, "Phòng 121", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 13, new DateTime(2026, 10, 6, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 6, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 14, "Phòng 122", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 14, new DateTime(2026, 10, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 15, "Phòng 123", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Nguyễn Văn Hùng", 15, new DateTime(2026, 10, 8, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 16, "Phòng 124", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Trần Quang Minh", 16, new DateTime(2026, 10, 9, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 9, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã lên lịch" },
                    { 17, "Phòng 125", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Trần Quang Minh", 17, new DateTime(2026, 9, 28, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 28, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 18, "Phòng 126", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Lê Thị Hạnh", 18, new DateTime(2026, 9, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 27, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 19, "Phòng 127", "Mang theo dụng cụ và linh kiện thay thế cơ bản", "Phạm Đức Anh", 19, new DateTime(2026, 9, 26, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 26, 11, 0, 0, 0, DateTimeKind.Unspecified), "Đã hoàn thành" },
                    { 20, "Phòng 104", "Đã hủy do kỹ thuật viên bận đột xuất", "Lê Thị Hạnh", 20, new DateTime(2026, 10, 6, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 6, 17, 0, 0, 0, DateTimeKind.Unspecified), "Đã hủy" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaSuaChua_MaYeuCau",
                table: "KetQuaSuaChua",
                column: "MaYeuCau",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LichSuaChua_KyThuatVien_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichSuaChua",
                columns: new[] { "KyThuatVien", "ThoiGianBatDau", "ThoiGianKetThuc" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuaChua_MaYeuCau",
                table: "LichSuaChua",
                column: "MaYeuCau",
                unique: true,
                filter: "[TrangThai] <> N'Đã hủy'");

            migrationBuilder.CreateIndex(
                name: "IX_LoaiThietBi_TenLoaiThietBi",
                table: "LoaiThietBi",
                column: "TenLoaiThietBi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NguoiYeuCau_MaTaiKhoan",
                table: "NguoiYeuCau",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_TenDangNhap",
                table: "TaiKhoan",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThietBi_MaLoaiThietBi",
                table: "ThietBi",
                column: "MaLoaiThietBi");

            migrationBuilder.CreateIndex(
                name: "IX_ThietBi_SoSeri",
                table: "ThietBi",
                column: "SoSeri",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauSuaChua_MaNguoiYeuCau",
                table: "YeuCauSuaChua",
                column: "MaNguoiYeuCau");

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauSuaChua_MaThietBi_TrangThai",
                table: "YeuCauSuaChua",
                columns: new[] { "MaThietBi", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauSuaChua_ThietBiMaThietBi",
                table: "YeuCauSuaChua",
                column: "ThietBiMaThietBi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQuaSuaChua");

            migrationBuilder.DropTable(
                name: "LichSuaChua");

            migrationBuilder.DropTable(
                name: "YeuCauSuaChua");

            migrationBuilder.DropTable(
                name: "NguoiYeuCau");

            migrationBuilder.DropTable(
                name: "ThietBi");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "LoaiThietBi");
        }
    }
}

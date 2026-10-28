using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Migrations
{
    /// <inheritdoc />
    public partial class AddKyThuatVienVaTaiKhoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LichSuaChua_KyThuatVien_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichSuaChua");

            migrationBuilder.AddColumn<int>(
                name: "MaKyThuatVien",
                table: "LichSuaChua",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "KyThuatVien",
                columns: table => new
                {
                    MaKyThuatVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ChuyenMon = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyThuatVien", x => x.MaKyThuatVien);
                    table.ForeignKey(
                        name: "FK_KyThuatVien_TaiKhoan_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 1,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 2,
                column: "MaKyThuatVien",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 3,
                column: "MaKyThuatVien",
                value: 3);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 4,
                column: "MaKyThuatVien",
                value: 4);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 5,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 6,
                column: "MaKyThuatVien",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 7,
                column: "MaKyThuatVien",
                value: 3);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 8,
                column: "MaKyThuatVien",
                value: 4);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 9,
                column: "MaKyThuatVien",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 10,
                column: "MaKyThuatVien",
                value: 3);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 11,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 12,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 13,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 14,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 15,
                column: "MaKyThuatVien",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 16,
                column: "MaKyThuatVien",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 17,
                column: "MaKyThuatVien",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 18,
                column: "MaKyThuatVien",
                value: 3);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 19,
                column: "MaKyThuatVien",
                value: 4);

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 20,
                column: "MaKyThuatVien",
                value: 3);

            migrationBuilder.InsertData(
                table: "TaiKhoan",
                columns: new[] { "MaTaiKhoan", "Email", "HoTen", "MatKhau", "TenDangNhap", "TrangThai", "VaiTro" },
                values: new object[,]
                {
                    { 24, "ktv01@uneti.edu.vn", "Nguyễn Văn Hùng", "123456", "ktv01", "Hoạt động", "Kỹ thuật viên" },
                    { 25, "ktv02@uneti.edu.vn", "Trần Quang Minh", "123456", "ktv02", "Hoạt động", "Kỹ thuật viên" },
                    { 26, "ktv03@uneti.edu.vn", "Lê Thị Hạnh", "123456", "ktv03", "Hoạt động", "Kỹ thuật viên" },
                    { 27, "ktv04@uneti.edu.vn", "Phạm Đức Anh", "123456", "ktv04", "Hoạt động", "Kỹ thuật viên" }
                });

            migrationBuilder.InsertData(
                table: "KyThuatVien",
                columns: new[] { "MaKyThuatVien", "ChuyenMon", "Email", "HoTen", "MaTaiKhoan", "SoDienThoai", "TrangThai" },
                values: new object[,]
                {
                    { 1, "Máy tính, thiết bị mạng", "ktv01@uneti.edu.vn", "Nguyễn Văn Hùng", 24, "0901000001", "Hoạt động" },
                    { 2, "Máy in, máy chiếu", "ktv02@uneti.edu.vn", "Trần Quang Minh", 25, "0901000002", "Hoạt động" },
                    { 3, "Thiết bị điện, điều hòa", "ktv03@uneti.edu.vn", "Lê Thị Hạnh", 26, "0901000003", "Hoạt động" },
                    { 4, "Thiết bị văn phòng", "ktv04@uneti.edu.vn", "Phạm Đức Anh", 27, "0901000004", "Hoạt động" }
                });

            // Preserve existing assignments as the schedule's technician name becomes a foreign key.
            migrationBuilder.Sql(@"UPDATE L
SET MaKyThuatVien = COALESCE(K.MaKyThuatVien, 1)
FROM LichSuaChua AS L
LEFT JOIN KyThuatVien AS K ON K.HoTen = L.KyThuatVien;");

            migrationBuilder.DropColumn(
                name: "KyThuatVien",
                table: "LichSuaChua");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuaChua_MaKyThuatVien_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichSuaChua",
                columns: new[] { "MaKyThuatVien", "ThoiGianBatDau", "ThoiGianKetThuc" });

            migrationBuilder.CreateIndex(
                name: "IX_KyThuatVien_MaTaiKhoan",
                table: "KyThuatVien",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuaChua_KyThuatVien_MaKyThuatVien",
                table: "LichSuaChua",
                column: "MaKyThuatVien",
                principalTable: "KyThuatVien",
                principalColumn: "MaKyThuatVien",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichSuaChua_KyThuatVien_MaKyThuatVien",
                table: "LichSuaChua");

            migrationBuilder.DropIndex(
                name: "IX_LichSuaChua_MaKyThuatVien_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichSuaChua");

            migrationBuilder.AddColumn<string>(
                name: "KyThuatVien",
                table: "LichSuaChua",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"UPDATE L
SET KyThuatVien = K.HoTen
FROM LichSuaChua AS L
INNER JOIN KyThuatVien AS K ON K.MaKyThuatVien = L.MaKyThuatVien;");

            migrationBuilder.DropTable(
                name: "KyThuatVien");

            migrationBuilder.DeleteData(table: "TaiKhoan", keyColumn: "MaTaiKhoan", keyValue: 24);
            migrationBuilder.DeleteData(table: "TaiKhoan", keyColumn: "MaTaiKhoan", keyValue: 25);
            migrationBuilder.DeleteData(table: "TaiKhoan", keyColumn: "MaTaiKhoan", keyValue: 26);
            migrationBuilder.DeleteData(table: "TaiKhoan", keyColumn: "MaTaiKhoan", keyValue: 27);

            migrationBuilder.DropColumn(
                name: "MaKyThuatVien",
                table: "LichSuaChua");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 1,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 2,
                column: "KyThuatVien",
                value: "Trần Quang Minh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 3,
                column: "KyThuatVien",
                value: "Lê Thị Hạnh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 4,
                column: "KyThuatVien",
                value: "Phạm Đức Anh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 5,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 6,
                column: "KyThuatVien",
                value: "Trần Quang Minh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 7,
                column: "KyThuatVien",
                value: "Lê Thị Hạnh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 8,
                column: "KyThuatVien",
                value: "Phạm Đức Anh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 9,
                column: "KyThuatVien",
                value: "Trần Quang Minh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 10,
                column: "KyThuatVien",
                value: "Lê Thị Hạnh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 11,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 12,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 13,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 14,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 15,
                column: "KyThuatVien",
                value: "Nguyễn Văn Hùng");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 16,
                column: "KyThuatVien",
                value: "Trần Quang Minh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 17,
                column: "KyThuatVien",
                value: "Trần Quang Minh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 18,
                column: "KyThuatVien",
                value: "Lê Thị Hạnh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 19,
                column: "KyThuatVien",
                value: "Phạm Đức Anh");

            migrationBuilder.UpdateData(
                table: "LichSuaChua",
                keyColumn: "MaLich",
                keyValue: 20,
                column: "KyThuatVien",
                value: "Lê Thị Hạnh");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuaChua_KyThuatVien_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichSuaChua",
                columns: new[] { "KyThuatVien", "ThoiGianBatDau", "ThoiGianKetThuc" });
        }
    }
}

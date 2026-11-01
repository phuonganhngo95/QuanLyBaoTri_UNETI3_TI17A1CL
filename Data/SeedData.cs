// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: Seed dữ liệu mẫu 


using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Data
{
    public static class SeedData
    {
        private const string MatKhauMau = "123456";

        // ----- Hằng số giá trị chuỗi (khớp với đề và các ràng buộc trong model của nhóm) -----
        private static class VaiTro { public const string Admin = "Admin", DieuPhoi = "Điều phối kỹ thuật", NguoiDung = "Người dùng"; }
        private static class TrangThaiTaiKhoan { public const string HoatDong = "Hoạt động", BiKhoa = "Bị khóa"; }
        private static class TrangThaiLoaiThietBi { public const string DangSuDung = "Đang sử dụng"; }
        private static class TrangThaiChung { public const string HoatDong = "Hoạt động", NgungHoatDong = "Ngừng hoạt động"; }
        private static class TrangThaiThietBi
        {
            public const string DangSuDung = "Đang sử dụng", DangSuaChua = "Đang sửa chữa", NgungSuDung = "Ngừng sử dụng", DaThanhLy = "Đã thanh lý";
        }
        private static class LoaiYeuCau { public const string BaoHanh = "Bảo hành", SuaChua = "Sửa chữa", BaoTriDinhKy = "Bảo trì định kỳ"; }
        private static class MucDoUuTien { public static readonly string[] TatCa = { "Thấp", "Trung bình", "Cao", "Khẩn cấp" }; }
        private static class TrangThaiYeuCau
        {
            public const string ChoTiepNhan = "Chờ tiếp nhận", DaTiepNhan = "Đã tiếp nhận", TuChoi = "Từ chối", ChoSuaChua = "Chờ sửa chữa",
                                DaSuaChua = "Đã sửa chữa", HoanThanh = "Hoàn thành", KhongSuaDuoc = "Không sửa được", DaHuy = "Đã hủy";
        }
        private static class TrangThaiLich { public const string DaLenLich = "Đã lên lịch", DaHoanThanh = "Đã hoàn thành", DaHuy = "Đã hủy"; }
        private static class KetQuaSua { public const string HoanThanh = "Hoàn thành", KhongSuaDuoc = "Không sửa được"; }

        // Nếu nhóm làm phần nâng cao (mã hóa mật khẩu) thì chỉ cần sửa hàm này.
        private static string BamMatKhau(string matKhau) => matKhau;

        /// <summary>Gọi trong OnModelCreating: modelBuilder.Seed();</summary>
        public static void Seed(this ModelBuilder modelBuilder)
        {
            // HasData KHÔNG được dùng DateTime.Now / Today (mỗi lần build sẽ khác => lỗi Migration).
            var homNay = new DateTime(2026, 10, 3);

            // ======================= 1. TÀI KHOẢN (ID 1..23) =======================
            var hoTens = new[]
            {
                "Nguyễn Văn An", "Trần Thị Bình", "Lê Văn Cường", "Phạm Thị Dung", "Hoàng Văn Em",
                "Vũ Thị Phương", "Đặng Văn Giang", "Bùi Thị Hà", "Ngô Văn Hải", "Đỗ Thị Lan",
                "Dương Văn Khoa", "Lý Thị Mai", "Phan Văn Nam", "Võ Thị Oanh", "Trịnh Văn Phúc",
                "Đinh Thị Quyên", "Mai Văn Sơn", "Tô Thị Thảo", "Lương Văn Tuấn", "Hồ Thị Yến"
            };

            var taiKhoans = new List<TaiKhoan>
            {
                new() { MaTaiKhoan = 1, TenDangNhap = "admin", MatKhau = BamMatKhau(MatKhauMau), HoTen = "Quản trị hệ thống", Email = "admin@system.gmail.com", VaiTro = VaiTro.Admin, TrangThai = TrangThaiTaiKhoan.HoatDong },
                new() { MaTaiKhoan = 2, TenDangNhap = "dieuphoi1", MatKhau = BamMatKhau(MatKhauMau), HoTen = "Nguyễn Minh Khôi", Email = "dieuphoi1@dp.gmail.com", VaiTro = VaiTro.DieuPhoi, TrangThai = TrangThaiTaiKhoan.HoatDong },
                new() { MaTaiKhoan = 3, TenDangNhap = "dieuphoi2", MatKhau = BamMatKhau(MatKhauMau), HoTen = "Trần Thu Hương", Email = "dieuphoi2@dp.gmail.com", VaiTro = VaiTro.DieuPhoi, TrangThai = TrangThaiTaiKhoan.HoatDong }
            };
            for (int i = 0; i < 20; i++)
            {
                taiKhoans.Add(new TaiKhoan
                {
                    MaTaiKhoan = 4 + i,                       // user01 = ID 4 ... user20 = ID 23
                    TenDangNhap = $"user{i + 1:D2}",
                    MatKhau = BamMatKhau(MatKhauMau),
                    HoTen = hoTens[i],
                    Email = $"user{i + 1:D2}@user.gmail.com",
                    VaiTro = VaiTro.NguoiDung,
                    TrangThai = i != 19 ? TrangThaiTaiKhoan.HoatDong : TrangThaiTaiKhoan.BiKhoa   // user20 bị khóa để test đăng nhập
                });
            }
            for (int i = 0; i < 4; i++)
            {
                taiKhoans.Add(new TaiKhoan
                {
                    MaTaiKhoan = 24 + i,
                    TenDangNhap = $"ktv{i + 1:D2}",
                    MatKhau = BamMatKhau(MatKhauMau),
                    HoTen = new[] { "Nguyễn Văn Hùng", "Trần Quang Minh", "Lê Thị Hạnh", "Phạm Đức Anh" }[i],
                    Email = $"ktv{i + 1:D2}@uneti.edu.vn",
                    VaiTro = "Kỹ thuật viên",
                    TrangThai = TrangThaiTaiKhoan.HoatDong
                });
            }
            modelBuilder.Entity<TaiKhoan>().HasData(taiKhoans);

            // ======================= 2. LOẠI THIẾT BỊ (ID 1..5) =======================
            modelBuilder.Entity<LoaiThietBi>().HasData(
                new LoaiThietBi { MaLoaiThietBi = 1, TenLoaiThietBi = "Máy tính", MoTa = "Máy tính để bàn và laptop", ChuKyBaoTriThang = 6, TrangThai = TrangThaiLoaiThietBi.DangSuDung },
                new LoaiThietBi { MaLoaiThietBi = 2, TenLoaiThietBi = "Máy in", MoTa = "Máy in, máy photocopy", ChuKyBaoTriThang = 6, TrangThai = TrangThaiLoaiThietBi.DangSuDung },
                new LoaiThietBi { MaLoaiThietBi = 3, TenLoaiThietBi = "Điều hòa", MoTa = "Điều hòa nhiệt độ", ChuKyBaoTriThang = 12, TrangThai = TrangThaiLoaiThietBi.DangSuDung },
                new LoaiThietBi { MaLoaiThietBi = 4, TenLoaiThietBi = "Máy chiếu", MoTa = "Máy chiếu phòng học, phòng họp", ChuKyBaoTriThang = 12, TrangThai = TrangThaiLoaiThietBi.DangSuDung },
                new LoaiThietBi { MaLoaiThietBi = 5, TenLoaiThietBi = "Thiết bị mạng", MoTa = "Switch, router, access point", ChuKyBaoTriThang = 12, TrangThai = TrangThaiLoaiThietBi.DangSuDung }
            );

            // ======================= 3. NGƯỜI YÊU CẦU (ID 1..20, 5 đơn vị x 4 người) =======================
            var donVis = new[] { "Phòng IT", "Phòng Hành chính", "Phòng Truyền Thông", "Phòng Nhân Sự", "Phòng Kế toán" };
            var chucVus = new[] { "Phó Phòng", "Chuyên viên", "Trưởng phòng", "Nhân viên" };

            var nguoiYeuCaus = new List<NguoiYeuCau>();
            for (int i = 0; i < 20; i++)
            {
                nguoiYeuCaus.Add(new NguoiYeuCau
                {
                    MaNguoiYeuCau = i + 1,
                    MaTaiKhoan = 4 + i,
                    HoTen = hoTens[i],
                    DonVi = donVis[i / 4],
                    ChucVu = chucVus[i % 4],
                    SoDienThoai = "0912345" + i.ToString("D3"),
                    Email = $"user{i + 1:D2}@uneti.edu.vn",
                    ViTriLamViec = $"Phòng {201 + i}",
                    TrangThai = i == 19 ? TrangThaiChung.NgungHoatDong : TrangThaiChung.HoatDong
                });
            }
            modelBuilder.Entity<NguoiYeuCau>().HasData(nguoiYeuCaus);

            // ======================= 4. THIẾT BỊ (ID 1..30, mỗi loại 6) =======================
            // Chỉ số d = 0..29 (MaThietBi = d + 1). Đơn vị quản lý = donVis[d % 5].
            //   d 0..9   : còn bảo hành          d 10..29 : hết bảo hành (một số không có bảo hành)
            //   d 18..26 : Đang sửa chữa         d 27     : Đã thanh lý        d 28,29 : Ngừng sử dụng
            //   còn lại  : Đang sử dụng
            var tenThietBis = new[]
            {
                "Máy tính Dell OptiPlex 3080", "Laptop HP ProBook 450", "Máy tính Lenovo ThinkCentre M70", "Laptop Dell Latitude 5420", "Máy tính Asus ExpertCenter D500", "Laptop Acer TravelMate P2",
                "Máy in HP LaserJet Pro M404dn", "Máy in Canon LBP6030", "Máy in Brother HL-L2321D", "Máy in Epson L3250", "Máy photocopy Ricoh MP 2014", "Máy in HP LaserJet M211d",
                "Điều hòa Daikin FTKC35", "Điều hòa Panasonic N12", "Điều hòa LG V13ENS", "Điều hòa Mitsubishi MS-HL25", "Điều hòa Samsung AR12", "Điều hòa Toshiba RAS-H10",
                "Máy chiếu Epson EB-X06", "Máy chiếu Sony VPL-DX221", "Máy chiếu Panasonic PT-LB426", "Máy chiếu ViewSonic PA503S", "Máy chiếu Optoma X371", "Máy chiếu BenQ MX550",
                "Switch Cisco SG350-28", "Router TP-Link ER605", "Access Point Ubiquiti U6", "Switch D-Link DGS-1210", "Router Mikrotik RB4011", "Access Point TP-Link EAP245"
            };
            var nhaSanXuats = new[]
            {
                "Dell", "HP", "Lenovo", "Dell", "Asus", "Acer", "HP", "Canon", "Brother", "Epson", "Ricoh", "HP",
                "Daikin", "Panasonic", "LG", "Mitsubishi", "Samsung", "Toshiba", "Epson", "Sony", "Panasonic", "ViewSonic", "Optoma", "BenQ",
                "Cisco", "TP-Link", "Ubiquiti", "D-Link", "Mikrotik", "TP-Link"
            };

            // Mô tả thông số kỹ thuật theo đúng thứ tự tenThietBis (textarea, tối đa 1000 ký tự)
            var moTaThongSos = new[]
            {
                // --- Máy tính (0..5) ---
                "CPU Intel Core i5-10500, RAM 8GB DDR4, SSD 256GB, Windows 11 Pro, cổng HDMI và DisplayPort",
                "CPU Intel Core i5-1135G7, RAM 8GB, SSD 512GB, màn hình 15.6 inch Full HD, pin 3 cell",
                "CPU Intel Core i3-10100, RAM 8GB DDR4, ổ cứng HDD 1TB, Windows 10 Pro, 6 cổng USB",
                "CPU Intel Core i7-1165G7, RAM 16GB, SSD 512GB, màn hình 14 inch Full HD, cảm biến vân tay",
                "CPU Intel Core i5-11400, RAM 16GB DDR4, SSD 512GB, Windows 11 Pro, Wi-Fi tích hợp",
                "CPU Intel Core i3-1115G4, RAM 8GB, SSD 256GB, màn hình 15.6 inch, trọng lượng khoảng 1,8 kg",
                // --- Máy in (6..11) ---
                "In laser đen trắng khổ A4, tốc độ 38 trang/phút, in 2 mặt tự động, kết nối USB và mạng LAN, độ phân giải 1200 dpi",
                "In laser đen trắng khổ A4, tốc độ 18 trang/phút, kết nối USB 2.0, sử dụng hộp mực Canon 325",
                "In laser đen trắng khổ A4, tốc độ 30 trang/phút, in 2 mặt tự động, kết nối USB, hộp mực TN-2385",
                "In phun màu đa năng (in, scan, copy), bình mực liên tục, kết nối USB và Wi-Fi, khổ A4",
                "Photocopy đen trắng khổ A3/A4, tốc độ 20 bản/phút, độ phân giải 600 dpi, bộ nhớ 1GB, khay giấy 250 tờ",
                "In laser đen trắng khổ A4, tốc độ 30 trang/phút, in 2 mặt tự động, kết nối USB",
                // --- Điều hòa (12..17) ---
                "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h (1,5 HP), gas R32, phù hợp phòng 15-20 m2",
                "Điều hòa 1 chiều, công suất 12.000 BTU/h, gas R32, điều khiển từ xa, chế độ làm lạnh nhanh",
                "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h, gas R32, chế độ ngủ đêm, lọc bụi mịn",
                "Điều hòa 1 chiều, công suất 9.000 BTU/h (1 HP), gas R32, phù hợp phòng dưới 15 m2",
                "Điều hòa 1 chiều Inverter, công suất 12.000 BTU/h, gas R32, dàn tản nhiệt chống ăn mòn",
                "Điều hòa 1 chiều, công suất 9.000 BTU/h (1 HP), gas R32, điều khiển từ xa, hẹn giờ bật tắt",
                // --- Máy chiếu (18..23) ---
                "Công nghệ 3LCD, độ sáng 3.600 lumens, độ phân giải XGA 1024x768, cổng HDMI và VGA, tuổi thọ đèn khoảng 6.000 giờ",
                "Công nghệ 3LCD, độ sáng 2.800 lumens, độ phân giải XGA, cổng HDMI và VGA, tuổi thọ đèn tới 6.000 giờ",
                "Công nghệ 3LCD, độ sáng 4.100 lumens, độ phân giải XGA, cổng HDMI, VGA và LAN",
                "Công nghệ DLP, độ sáng 3.600 lumens, độ phân giải SVGA 800x600, cổng HDMI và VGA",
                "Công nghệ DLP, độ sáng 3.800 lumens, độ phân giải XGA, cổng HDMI và VGA",
                "Công nghệ DLP, độ sáng 3.600 lumens, độ phân giải XGA, cổng HDMI và VGA, loa tích hợp 10W",
                // --- Thiết bị mạng (24..29) ---
                "Switch quản lý Layer 3, 24 cổng Gigabit RJ45, 2 cổng combo và 2 cổng SFP, lắp tủ rack 19 inch",
                "Router VPN Gigabit đa WAN (tối đa 4 WAN), cân bằng tải, 5 cổng Gigabit, hỗ trợ quản lý Omada",
                "Access Point Wi-Fi 6 băng tần kép 2.4GHz và 5GHz, cấp nguồn PoE, quản lý bằng UniFi, gắn trần hoặc tường",
                "Switch Smart Managed 24 cổng Gigabit và 4 cổng SFP, hỗ trợ VLAN và QoS, lắp tủ rack 19 inch",
                "Router 10 cổng Gigabit Ethernet, 1 cổng SFP+ 10Gbps, CPU 4 nhân 1,4GHz, RAM 1GB, hệ điều hành RouterOS",
                "Access Point Wi-Fi AC1750 băng tần kép, 3 ăng-ten, cấp nguồn PoE 802.3at, quản lý tập trung bằng Omada"
            };

            var thietBis = new List<ThietBi>();
            for (int d = 0; d < 30; d++)
            {
                var ngayMua = d < 10 ? homNay.AddDays(-(560 + d * 10)) : homNay.AddDays(-(800 + d * 37));
                // HanBaoHanh là trường bắt buộc => thiết bị hết bảo hành vẫn có ngày (đã qua)
                DateTime hanBH = d < 10 ? ngayMua.AddMonths(24) : ngayMua.AddMonths(12 + (d % 2) * 12);

                string trangThai =
                    (d >= 18 && d <= 26) ? TrangThaiThietBi.DangSuaChua :
                    d == 27 ? TrangThaiThietBi.DaThanhLy :
                    (d == 28 || d == 29) ? TrangThaiThietBi.NgungSuDung :
                    TrangThaiThietBi.DangSuDung;

                thietBis.Add(new ThietBi
                {
                    MaThietBi = d + 1,
                    TenThietBi = tenThietBis[d],
                    MaLoaiThietBi = d / 6 + 1,
                    SoSeri = $"SN-{d + 1:D4}",
                    NhaSanXuat = nhaSanXuats[d],
                    NgayMua = ngayMua,
                    HanBaoHanh = hanBH,
                    DonViQuanLy = donVis[d % 5],
                    ViTriLapDat = $"Phòng {101 + d}",
                    MoTaThongSo = moTaThongSos[d],
                    GhiChu = "Thiết bị cấp phát theo kế hoạch năm",
                    TrangThai = trangThai
                });
            }
            modelBuilder.Entity<ThietBi>().HasData(thietBis);

            // ======================= 5. YÊU CẦU SỬA CHỮA (ID 1..45) =======================
            var moTas = new[]
            {
                "Máy không khởi động được, đèn nguồn không sáng.", "Máy chạy chậm, thường xuyên bị treo khi mở nhiều phần mềm.", "Màn hình bị nhấp nháy và xuất hiện sọc ngang.",
                "Máy in bị kẹt giấy liên tục, bản in mờ.", "Máy in không nhận lệnh in từ máy tính.", "Hộp mực báo lỗi và bản in có vệt đen.",
                "Điều hòa chạy nhưng không mát, có tiếng ồn lạ.", "Điều hòa bị chảy nước ở dàn lạnh.", "Điều hòa không nhận lệnh từ điều khiển.",
                "Máy chiếu hình ảnh bị mờ, màu sắc sai lệch.", "Máy chiếu tự tắt sau vài phút sử dụng.", "Máy chiếu không nhận tín hiệu HDMI.",
                "Thiết bị mạng mất kết nối liên tục.", "Đèn báo lỗi nhấp nháy, tốc độ mạng rất chậm.", "Thiết bị nóng bất thường và tự khởi động lại."
            };

            var ktvs = new[] { "Nguyễn Văn Hùng", "Trần Quang Minh", "Lê Thị Hạnh", "Phạm Đức Anh" };
            modelBuilder.Entity<KyThuatVien>().HasData(
                new KyThuatVien { MaKyThuatVien = 1, MaTaiKhoan = 24, HoTen = ktvs[0], SoDienThoai = "0901000001", Email = "ktv01@uneti.edu.vn", ChuyenMon = "Máy tính, thiết bị mạng", TrangThai = TrangThaiChung.HoatDong },
                new KyThuatVien { MaKyThuatVien = 2, MaTaiKhoan = 25, HoTen = ktvs[1], SoDienThoai = "0901000002", Email = "ktv02@uneti.edu.vn", ChuyenMon = "Máy in, máy chiếu", TrangThai = TrangThaiChung.HoatDong },
                new KyThuatVien { MaKyThuatVien = 3, MaTaiKhoan = 26, HoTen = ktvs[2], SoDienThoai = "0901000003", Email = "ktv03@uneti.edu.vn", ChuyenMon = "Thiết bị điện, điều hòa", TrangThai = TrangThaiChung.HoatDong },
                new KyThuatVien { MaKyThuatVien = 4, MaTaiKhoan = 27, HoTen = ktvs[3], SoDienThoai = "0901000004", Email = "ktv04@uneti.edu.vn", ChuyenMon = "Thiết bị văn phòng", TrangThai = TrangThaiChung.HoatDong });

            // Mỗi phần tử: yêu cầu + thông tin lịch/kết quả đi kèm (nếu có)
            var ke = new List<(YeuCauSuaChua yc, string? ktv, DateTime? bat, string? trangThaiLich, string? ketQua)>();
            int dem = 0;

            // d = chỉ số thiết bị (0..29); uuTien = chỉ số trong MucDoUuTien.TatCa (0 Thấp .. 3 Khẩn cấp).
            // MaYeuCau gán theo thứ tự tạo: 1, 2, 3...
            YeuCauSuaChua TaoYeuCau(int d, string trangThai, DateTime ngayGui, int uuTien)
            {
                int k = dem++;
                var nguoi = nguoiYeuCaus[(d % 5) * 4 + (k % 3)];     // cùng đơn vị với thiết bị, không dùng user cuối của đơn vị
                string loai = (d < 10 && k % 3 == 0) ? LoaiYeuCau.BaoHanh              // chỉ thiết bị còn bảo hành mới có "Bảo hành"
                            : (k % 2 == 0 ? LoaiYeuCau.SuaChua : LoaiYeuCau.BaoTriDinhKy);

                var yc = new YeuCauSuaChua
                {
                    MaYeuCau = k + 1,
                    MaNguoiYeuCau = nguoi.MaNguoiYeuCau,
                    MaThietBi = d + 1,
                    LoaiYeuCau = loai,
                    MoTaSuCo = moTas[(d / 6) * 3 + k % 3],
                    MucDoUuTien = MucDoUuTien.TatCa[uuTien],
                    NgayGui = ngayGui,
                    TrangThai = trangThai
                };

                if (trangThai == TrangThaiYeuCau.TuChoi)
                {
                    yc.NgayXuLy = ngayGui.AddDays(1);
                    yc.NhanXetTiepNhan = "Thiết bị không thuộc phạm vi bảo trì của đơn vị, đề nghị liên hệ nhà cung cấp.";
                }
                else if (trangThai != TrangThaiYeuCau.ChoTiepNhan && trangThai != TrangThaiYeuCau.DaHuy)
                {
                    yc.NgayXuLy = ngayGui.AddDays(1);
                    yc.NhanXetTiepNhan = "Đã tiếp nhận, sẽ sắp xếp kỹ thuật viên xử lý.";
                }
                return yc;
            }

            // 5.1 HOÀN THÀNH (8): thiết bị 0 có 3 lần trong 12 tháng (-240, -150, -60 ngày) => cảnh báo "hỏng lặp lại"
            //     5 lần còn lại rải ở các thiết bị 1,2,5,10,14 để thống kê theo tháng / loại / KTV.
            {
                int[] thietBiHT = { 0, 0, 0, 1, 2, 5, 10, 14 };
                int[] ngayTruoc = { 240, 150, 60, 300, 270, 200, 120, 90 };
                int[] uuTienHT = { 1, 3, 2, 0, 2, 1, 3, 0 };
                for (int i = 0; i < 8; i++)
                {
                    var ngayGui = homNay.AddDays(-ngayTruoc[i]).AddHours(9);
                    var yc = TaoYeuCau(thietBiHT[i], TrangThaiYeuCau.HoanThanh, ngayGui, uuTienHT[i]);
                    var bat = ngayGui.Date.AddDays(2).AddHours(8 + (i % 3) * 3);
                    ke.Add((yc, ktvs[i % 4], bat, TrangThaiLich.DaHoanThanh, KetQuaSua.HoanThanh));
                }
            }

            // 5.2 KHÔNG SỬA ĐƯỢC (2): thiết bị 28, 29 => Ngừng sử dụng
            {
                var g1 = homNay.AddDays(-110).AddHours(9);
                var g2 = homNay.AddDays(-75).AddHours(9);
                ke.Add((TaoYeuCau(28, TrangThaiYeuCau.KhongSuaDuoc, g1, 3), ktvs[1], g1.Date.AddDays(2).AddHours(15), TrangThaiLich.DaHoanThanh, KetQuaSua.KhongSuaDuoc));
                ke.Add((TaoYeuCau(29, TrangThaiYeuCau.KhongSuaDuoc, g2, 2), ktvs[2], g2.Date.AddDays(2).AddHours(15), TrangThaiLich.DaHoanThanh, KetQuaSua.KhongSuaDuoc));
            }

            // 5.3 CHỜ SỬA CHỮA (6): thiết bị 18..23. KTV Hùng có 5 việc (lịch 08:00-11:00 các ngày +1..+5) => cảnh báo "quá tải"
            {
                int[] uuTienCSC = { 3, 2, 2, 1, 0, 3 };
                for (int j = 0; j < 6; j++)
                {
                    var yc = TaoYeuCau(18 + j, TrangThaiYeuCau.ChoSuaChua, homNay.AddDays(-(15 - j)).AddHours(9), uuTienCSC[j]);
                    string ktv = j < 5 ? ktvs[0] : ktvs[1];
                    ke.Add((yc, ktv, homNay.AddDays(1 + j).AddHours(8), TrangThaiLich.DaLenLich, null));
                }
            }

            // 5.4 ĐÃ SỬA CHỮA (3): thiết bị 24..26, lịch đã hoàn thành, CHƯA có kết quả => test cập nhật kết quả
            {
                int[] uuTienDSC = { 2, 1, 3 };
                for (int j = 0; j < 3; j++)
                {
                    var yc = TaoYeuCau(24 + j, TrangThaiYeuCau.DaSuaChua, homNay.AddDays(-(20 - j)).AddHours(9), uuTienDSC[j]);
                    ke.Add((yc, ktvs[j + 1], homNay.AddDays(-(5 + j)).AddHours(8), TrangThaiLich.DaHoanThanh, null));
                }
            }

            // 5.5 ĐÃ TIẾP NHẬN (4): thiết bị 3..6 (chưa lập lịch). Yêu cầu đầu tiên từng có 1 lịch bị hủy.
            YeuCauSuaChua? ycCoLichHuy = null;
            {
                int[] uuTienDTN = { 2, 1, 3, 0 };
                for (int j = 0; j < 4; j++)
                {
                    var yc = TaoYeuCau(3 + j, TrangThaiYeuCau.DaTiepNhan, homNay.AddDays(-(9 - j)).AddHours(9), uuTienDTN[j]);
                    if (j == 0) ycCoLichHuy = yc;
                    ke.Add((yc, null, null, null, null));
                }
            }

            // 5.6 CHỜ TIẾP NHẬN (6): thiết bị 7..12, có mức Khẩn cấp để test sắp xếp / nổi bật
            {
                int[] uuTienCTN = { 3, 3, 2, 1, 0, 2 };
                for (int j = 0; j < 6; j++)
                    ke.Add((TaoYeuCau(7 + j, TrangThaiYeuCau.ChoTiepNhan, homNay.AddDays(-(j + 1)).AddHours(9), uuTienCTN[j]), null, null, null, null));
            }

            // 5.7 TỪ CHỐI (8) và ĐÃ HỦY (8): các yêu cầu đã kết thúc, đặt ở thiết bị 0..2, 13..17 (đang rảnh)
            {
                int[] thietBiTC = { 13, 14, 15, 16, 17, 1, 2, 0 };
                int[] thietBiHuy = { 16, 17, 13, 14, 15, 2, 1, 0 };
                int[] uuTienTC = { 0, 1, 2, 1, 0, 2, 1, 0 };
                int[] uuTienHuy = { 1, 0, 2, 0, 1, 2, 0, 1 };
                for (int j = 0; j < 8; j++)
                {
                    ke.Add((TaoYeuCau(thietBiTC[j], TrangThaiYeuCau.TuChoi, homNay.AddDays(-50 + j * 3).AddHours(9), uuTienTC[j]), null, null, null, null));
                    ke.Add((TaoYeuCau(thietBiHuy[j], TrangThaiYeuCau.DaHuy, homNay.AddDays(-45 + j * 3).AddHours(10), uuTienHuy[j]), null, null, null, null));
                }
            }

            modelBuilder.Entity<YeuCauSuaChua>().HasData(ke.Select(x => x.yc));

            // ======================= 6. LỊCH SỬA CHỮA (ID 1..20) & 7. KẾT QUẢ (ID 1..10) =======================
            var lichs = new List<LichSuaChua>();
            var ketQuas = new List<KetQuaSuaChua>();
            var nguyenNhans = new[] { "Hỏng nguồn", "Lỏng cáp kết nối", "Bám bụi, quá nhiệt", "Hỏng linh kiện điện tử", "Lỗi phần mềm / firmware" };
            var cachKhacPhucs = new[] { "Thay nguồn mới", "Vệ sinh và cắm lại cáp", "Vệ sinh, tra keo tản nhiệt", "Thay linh kiện hỏng", "Cài đặt lại phần mềm" };

            int n = 0;
            foreach (var x in ke)
            {
                if (x.bat == null) continue;

                lichs.Add(new LichSuaChua
                {
                    MaLich = lichs.Count + 1,
                    MaYeuCau = x.yc.MaYeuCau,
                    ThoiGianBatDau = x.bat.Value,
                    ThoiGianKetThuc = x.bat.Value.AddHours(x.ketQua == KetQuaSua.KhongSuaDuoc ? 2 : 3),
                    MaKyThuatVien = Array.IndexOf(ktvs, x.ktv!) + 1,
                    DiaDiem = thietBis[x.yc.MaThietBi - 1].ViTriLapDat,
                    GhiChu = "Mang theo dụng cụ và linh kiện thay thế cơ bản",
                    TrangThai = x.trangThaiLich!
                });

                if (x.ketQua == KetQuaSua.HoanThanh)
                {
                    ketQuas.Add(new KetQuaSuaChua
                    {
                        MaKetQua = ketQuas.Count + 1,
                        MaYeuCau = x.yc.MaYeuCau,
                        NguyenNhan = nguyenNhans[n % 5],
                        CachKhacPhuc = cachKhacPhucs[n % 5],
                        ChiPhiLinhKien = (n % 5 + 1) * 150000m,
                        ChiPhiNhanCong = 100000m + (n % 3) * 50000m,
                        KetQua = KetQuaSua.HoanThanh,
                        NgayCapNhat = x.bat.Value.AddHours(4)
                    });
                    n++;
                }
                else if (x.ketQua == KetQuaSua.KhongSuaDuoc)
                {
                    ketQuas.Add(new KetQuaSuaChua
                    {
                        MaKetQua = ketQuas.Count + 1,
                        MaYeuCau = x.yc.MaYeuCau,
                        NguyenNhan = "Linh kiện chính hỏng nặng, không còn linh kiện thay thế",
                        CachKhacPhuc = "Đề xuất ngừng sử dụng và làm thủ tục thanh lý",
                        ChiPhiLinhKien = 0m,
                        ChiPhiNhanCong = 100000m,
                        KetQua = KetQuaSua.KhongSuaDuoc,
                        NgayCapNhat = x.bat.Value.AddHours(3)
                    });
                }
            }

            // Lịch thứ 20: lịch ĐÃ HỦY của yêu cầu "Đã tiếp nhận" => kiểm tra trùng lịch phải bỏ qua lịch đã hủy
            if (ycCoLichHuy != null)
            {
                var bat = homNay.AddDays(3).AddHours(14);
                lichs.Add(new LichSuaChua
                {
                    MaLich = lichs.Count + 1,
                    MaYeuCau = ycCoLichHuy.MaYeuCau,
                    ThoiGianBatDau = bat,
                    ThoiGianKetThuc = bat.AddHours(3),
                    MaKyThuatVien = 3,
                    DiaDiem = thietBis[ycCoLichHuy.MaThietBi - 1].ViTriLapDat,
                    GhiChu = "Đã hủy do kỹ thuật viên bận đột xuất",
                    TrangThai = TrangThaiLich.DaHuy
                });
            }

            modelBuilder.Entity<LichSuaChua>().HasData(lichs);
            modelBuilder.Entity<KetQuaSuaChua>().HasData(ketQuas);
        }
    }
}

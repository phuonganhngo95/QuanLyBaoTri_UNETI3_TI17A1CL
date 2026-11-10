using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.ViewModels;

namespace QuanLyBaoTri_UNETI3_TI17A1CL.Services;

public sealed class LichSuaChuaService(ILichSuaChuaRepository repository) : ILichSuaChuaService
{
    public async Task<PaginatedViewModel<LichSuaChua>> GetSchedulesAsync(string? role, int? accountId, int page = 1)
    {
        page = Math.Max(1, page);
        var result = await repository.GetPagedAsync(role, accountId, page);
        var lastPage = Math.Max(1, result.TotalPages);
        return page > lastPage
            ? await repository.GetPagedAsync(role, accountId, lastPage)
            : result;
    }
    public Task<KyThuatVien?> GetTechnicianByAccountAsync(int accountId) => repository.GetTechnicianByAccountAsync(accountId);

    public Task<LichSuaChua?> GetDetailsAsync(int id) => repository.GetWithRequestAsync(id);
    public Task<LichSuaChua?> GetForEditAsync(int id) => repository.GetWithRequestAsync(id);

    public Task<List<YeuCauSuaChua>> GetSchedulableRequestsAsync(int? selected = null) => repository.YeuCauQuery()
        .Where(y => selected.HasValue ? y.MaYeuCau == selected.Value : y.TrangThai == "Đã tiếp nhận")
        .Include(y => y.ThietBi).OrderBy(y => y.MaYeuCau).ToListAsync();

    public Task<List<KyThuatVien>> GetActiveTechniciansAsync() => repository.KyThuatVienQuery()
        .Where(k => k.TrangThai == "Hoạt động" && k.TaiKhoan != null && k.TaiKhoan.TrangThai == "Hoạt động" && k.TaiKhoan.VaiTro == "Kỹ thuật viên")
        .Include(k => k.TaiKhoan).OrderBy(k => k.HoTen).ToListAsync();

    public async Task<(bool Success, string? Error)> CreateAsync(LichSuaChua schedule)
    {
        var request = await repository.YeuCauQuery().Include(y => y.ThietBi).FirstOrDefaultAsync(y => y.MaYeuCau == schedule.MaYeuCau);
        if (request == null || request.TrangThai != "Đã tiếp nhận") return (false, "Chỉ yêu cầu ở trạng thái 'Đã tiếp nhận' mới được lập lịch.");
        if (await repository.HasResultAsync(schedule.MaYeuCau)) return (false, "Yêu cầu này đã có kết quả sửa chữa.");
        if (await repository.HasConflictAsync(schedule, request.MaThietBi)) return (false, "Kỹ thuật viên hoặc thiết bị đã có lịch trùng thời gian.");
        await using var transaction = await repository.BeginTransactionAsync();
        schedule.TrangThai = "Đã lên lịch";
        request.TrangThai = "Chờ sửa chữa";
        request.ThietBi!.TrangThai = "Đang sửa chữa";
        repository.Add(schedule);
        await repository.SaveChangesAsync();
        await transaction.CommitAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(LichSuaChua input)
    {
        var schedule = await repository.GetWithRequestAsync(input.MaLich);
        if (schedule == null) return (false, "NOT_FOUND");
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua?.TrangThai != "Chờ sửa chữa") return (false, "Không thể sửa lịch đã hoàn thành, đã hủy hoặc không còn chờ sửa chữa.");
        if (await repository.HasConflictAsync(input, schedule.YeuCauSuaChua.MaThietBi, schedule.MaLich)) return (false, "Kỹ thuật viên hoặc thiết bị đã có lịch trùng thời gian.");
        schedule.ThoiGianBatDau = input.ThoiGianBatDau;
        schedule.ThoiGianKetThuc = input.ThoiGianKetThuc;
        schedule.MaKyThuatVien = input.MaKyThuatVien;
        schedule.DiaDiem = input.DiaDiem;
        schedule.GhiChu = input.GhiChu;
        await repository.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> CancelAsync(int id)
    {
        var schedule = await repository.GetWithRequestAsync(id);
        if (schedule == null) return (false, "NOT_FOUND");
        if (schedule.TrangThai != "Đã lên lịch" || schedule.YeuCauSuaChua == null || schedule.YeuCauSuaChua.TrangThai != "Chờ sửa chữa" || await repository.HasResultAsync(schedule.MaYeuCau)) return (false, "Không thể hủy lịch đã hoàn thành hoặc đã ghi nhận kết quả.");
        await using var transaction = await repository.BeginTransactionAsync();
        schedule.TrangThai = "Đã hủy";
        schedule.YeuCauSuaChua.TrangThai = "Đã tiếp nhận";
        if (schedule.YeuCauSuaChua.ThietBi != null) schedule.YeuCauSuaChua.ThietBi.TrangThai = "Đang sử dụng";
        await repository.SaveChangesAsync();
        await transaction.CommitAsync();
        return (true, null);
    }
}

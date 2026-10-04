// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: Tạo controller LoaiThietBisController.cs
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using Microsoft.AspNetCore.Mvc;
[PhanQuyen("Admin")]
public class LoaiThietBisController : Controller
{
    private readonly AppDbContext _context;

    // Trạng thái hợp lệ của loại thiết bị (khớp với SeedData: "Đang sử dụng")
    private static readonly string[] TrangThaiHopLe = { "Đang sử dụng", "Ngừng sử dụng" };

    public LoaiThietBisController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LOAITHIETBIS
    public async Task<IActionResult> Index()
    {
        return View(await _context.LoaiThietBi.ToListAsync());
    }

    // GET: LOAITHIETBIS/Details?maloaithietbi=5
    public async Task<IActionResult> Details(int? maloaithietbi)
    {
        if (maloaithietbi == null)
        {
            return NotFound();
        }

        var loaithietbi = await _context.LoaiThietBi
            .FirstOrDefaultAsync(m => m.MaLoaiThietBi == maloaithietbi);
        if (loaithietbi == null)
        {
            return NotFound();
        }

        return View(loaithietbi);
    }

    // GET: LOAITHIETBIS/Create
    public IActionResult Create()
    {
        return View(new LoaiThietBi { TrangThai = "Đang sử dụng" });
    }

    // POST: LOAITHIETBIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaLoaiThietBi,TenLoaiThietBi,MoTa,ChuKyBaoTriThang,TrangThai")] LoaiThietBi loaithietbi)
    {
        loaithietbi.TenLoaiThietBi = loaithietbi.TenLoaiThietBi?.Trim() ?? string.Empty;
        KiemTraTrangThai(loaithietbi);

        // Tên loại thiết bị không được trùng (EF Core + LINQ)
        if (!string.IsNullOrEmpty(loaithietbi.TenLoaiThietBi))
        {
            var daTonTai = await _context.LoaiThietBi
                .AnyAsync(x => x.TenLoaiThietBi == loaithietbi.TenLoaiThietBi);

            if (daTonTai)
            {
                ModelState.AddModelError("TenLoaiThietBi", "Tên loại thiết bị đã tồn tại.");
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(loaithietbi);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm loại thiết bị \"{loaithietbi.TenLoaiThietBi}\".";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                // Trường hợp hiếm: trùng tên do thao tác đồng thời (Unique Index chặn lại)
                ModelState.AddModelError("TenLoaiThietBi", "Tên loại thiết bị đã tồn tại.");
            }
        }
        return View(loaithietbi);
    }

    // GET: LOAITHIETBIS/Edit?maloaithietbi=5
    public async Task<IActionResult> Edit(int? maloaithietbi)
    {
        if (maloaithietbi == null)
        {
            return NotFound();
        }

        var loaithietbi = await _context.LoaiThietBi.FindAsync(maloaithietbi);
        if (loaithietbi == null)
        {
            return NotFound();
        }
        return View(loaithietbi);
    }

    // POST: LOAITHIETBIS/Edit
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? maloaithietbi, [Bind("MaLoaiThietBi,TenLoaiThietBi,MoTa,ChuKyBaoTriThang,TrangThai")] LoaiThietBi loaithietbi)
    {
        if (maloaithietbi != loaithietbi.MaLoaiThietBi)
        {
            return NotFound();
        }

        loaithietbi.TenLoaiThietBi = loaithietbi.TenLoaiThietBi?.Trim() ?? string.Empty;
        KiemTraTrangThai(loaithietbi);

        // Tên loại thiết bị không được trùng, loại trừ chính loại đang sửa
        if (!string.IsNullOrEmpty(loaithietbi.TenLoaiThietBi))
        {
            var daTonTai = await _context.LoaiThietBi
                .AnyAsync(x =>
                    x.TenLoaiThietBi == loaithietbi.TenLoaiThietBi &&
                    x.MaLoaiThietBi != loaithietbi.MaLoaiThietBi);

            if (daTonTai)
            {
                ModelState.AddModelError("TenLoaiThietBi", "Tên loại thiết bị đã tồn tại.");
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(loaithietbi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoaiThietBiExists(loaithietbi.MaLoaiThietBi))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("TenLoaiThietBi", "Tên loại thiết bị đã tồn tại.");
                return View(loaithietbi);
            }
            TempData["Success"] = $"Đã cập nhật loại thiết bị \"{loaithietbi.TenLoaiThietBi}\".";
            return RedirectToAction(nameof(Index));
        }
        return View(loaithietbi);
    }

    // GET: LOAITHIETBIS/Delete?maloaithietbi=5
    public async Task<IActionResult> Delete(int? maloaithietbi)
    {
        if (maloaithietbi == null)
        {
            return NotFound();
        }

        var loaithietbi = await _context.LoaiThietBi
            .FirstOrDefaultAsync(m => m.MaLoaiThietBi == maloaithietbi);
        if (loaithietbi == null)
        {
            return NotFound();
        }

        return View(loaithietbi);
    }

    // POST: LOAITHIETBIS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? maloaithietbi)
    {
        if (maloaithietbi == null)
        {
            return NotFound();
        }

        var loaithietbi = await _context.LoaiThietBi.FindAsync(maloaithietbi);
        if (loaithietbi == null)
        {
            return RedirectToAction(nameof(Index));
        }

        // Đề bài: không xóa loại thiết bị nếu còn thiết bị thuộc loại này
        var coThietBi = await _context.ThietBi
            .AnyAsync(x => x.MaLoaiThietBi == maloaithietbi);

        if (coThietBi)
        {
            TempData["Error"] =
                "Không thể xóa loại thiết bị vì đang có thiết bị liên quan. " +
                "Hãy chuyển trạng thái sang \"Ngừng sử dụng\" thay vì xóa.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.LoaiThietBi.Remove(loaithietbi);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa loại thiết bị \"{loaithietbi.TenLoaiThietBi}\".";
        }
        catch (DbUpdateException)
        {
            // Lớp bảo vệ thứ hai: khóa ngoại (DeleteBehavior.Restrict) vẫn chặn nếu có dữ liệu liên quan
            TempData["Error"] = "Không thể xóa loại thiết bị vì đang có dữ liệu liên quan.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool LoaiThietBiExists(int? maloaithietbi)
    {
        return _context.LoaiThietBi.Any(e => e.MaLoaiThietBi == maloaithietbi);
    }

    // Trạng thái chỉ được chọn trong danh sách cho phép, không nhập tùy ý
    private void KiemTraTrangThai(LoaiThietBi loaithietbi)
    {
        if (!TrangThaiHopLe.Contains(loaithietbi.TrangThai))
        {
            ModelState.AddModelError("TrangThai", "Trạng thái không hợp lệ.");
        }
    }
}
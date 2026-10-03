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

    public LoaiThietBisController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LOAITHIETBIS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.LoaiThietBi.ToListAsync());
    }

    // GET: LOAITHIETBIS/Details/5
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
        return View();
    }

    // POST: LOAITHIETBIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaLoaiThietBi,TenLoaiThietBi,MoTa,ChuKyBaoTriThang,TrangThai")] LoaiThietBi loaithietbi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(loaithietbi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(loaithietbi);
    }

    // GET: LOAITHIETBIS/Edit/5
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

    // POST: LOAITHIETBIS/Edit/5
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
            return RedirectToAction(nameof(Index));
        }
        return View(loaithietbi);
    }

    // GET: LOAITHIETBIS/Delete/5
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

    // POST: LOAITHIETBIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? maloaithietbi)
    {
        var loaithietbi = await _context.LoaiThietBi.FindAsync(maloaithietbi);
        if (loaithietbi != null)
        {
            _context.LoaiThietBi.Remove(loaithietbi);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool LoaiThietBiExists(int? maloaithietbi)
    {
        return _context.LoaiThietBi.Any(e => e.MaLoaiThietBi == maloaithietbi);
    }
}

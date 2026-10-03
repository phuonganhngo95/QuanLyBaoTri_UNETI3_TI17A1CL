// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: làm LichSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class LichSuaChuasController : Controller
{
    private readonly AppDbContext _context;

    public LichSuaChuasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LICHSUACHUAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.LichSuaChua.ToListAsync());
    }

    // GET: LICHSUACHUAS/Details/5
    public async Task<IActionResult> Details(int? malich)
    {
        if (malich == null)
        {
            return NotFound();
        }

        var lichsuachua = await _context.LichSuaChua
            .FirstOrDefaultAsync(m => m.MaLich == malich);
        if (lichsuachua == null)
        {
            return NotFound();
        }

        return View(lichsuachua);
    }

    // GET: LICHSUACHUAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LICHSUACHUAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaLich,MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,KyThuatVien,DiaDiem,GhiChu,TrangThai,YeuCauSuaChua")] LichSuaChua lichsuachua)
    {
        if (ModelState.IsValid)
        {
            _context.Add(lichsuachua);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(lichsuachua);
    }

    // GET: LICHSUACHUAS/Edit/5
    public async Task<IActionResult> Edit(int? malich)
    {
        if (malich == null)
        {
            return NotFound();
        }

        var lichsuachua = await _context.LichSuaChua.FindAsync(malich);
        if (lichsuachua == null)
        {
            return NotFound();
        }
        return View(lichsuachua);
    }

    // POST: LICHSUACHUAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? malich, [Bind("MaLich,MaYeuCau,ThoiGianBatDau,ThoiGianKetThuc,KyThuatVien,DiaDiem,GhiChu,TrangThai,YeuCauSuaChua")] LichSuaChua lichsuachua)
    {
        if (malich != lichsuachua.MaLich)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(lichsuachua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LichSuaChuaExists(lichsuachua.MaLich))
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
        return View(lichsuachua);
    }

    // GET: LICHSUACHUAS/Delete/5
    public async Task<IActionResult> Delete(int? malich)
    {
        if (malich == null)
        {
            return NotFound();
        }

        var lichsuachua = await _context.LichSuaChua
            .FirstOrDefaultAsync(m => m.MaLich == malich);
        if (lichsuachua == null)
        {
            return NotFound();
        }

        return View(lichsuachua);
    }

    // POST: LICHSUACHUAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? malich)
    {
        var lichsuachua = await _context.LichSuaChua.FindAsync(malich);
        if (lichsuachua != null)
        {
            _context.LichSuaChua.Remove(lichsuachua);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool LichSuaChuaExists(int? malich)
    {
        return _context.LichSuaChua.Any(e => e.MaLich == malich);
    }
}

// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm YeuCauSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class YeuCauSuaChuasController : Controller
{
    private readonly AppDbContext _context;

    public YeuCauSuaChuasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: YEUCAUSUACHUAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.YeuCauSuaChua.ToListAsync());
    }

    // GET: YEUCAUSUACHUAS/Details/5
    public async Task<IActionResult> Details(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua
            .FirstOrDefaultAsync(m => m.MaYeuCau == mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }

        return View(yeucausuachua);
    }

    // GET: YEUCAUSUACHUAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: YEUCAUSUACHUAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaYeuCau,MaNguoiYeuCau,MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien,NgayGui,TrangThai,NgayXuLy,NhanXetTiepNhan,NguoiYeuCau,ThietBi,LichSuaChuas,KetQuaSuaChua")] YeuCauSuaChua yeucausuachua)
    {
        if (ModelState.IsValid)
        {
            _context.Add(yeucausuachua);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(yeucausuachua);
    }

    // GET: YEUCAUSUACHUAS/Edit/5
    public async Task<IActionResult> Edit(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua.FindAsync(mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }
        return View(yeucausuachua);
    }

    // POST: YEUCAUSUACHUAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mayeucau, [Bind("MaYeuCau,MaNguoiYeuCau,MaThietBi,LoaiYeuCau,MoTaSuCo,MucDoUuTien,NgayGui,TrangThai,NgayXuLy,NhanXetTiepNhan,NguoiYeuCau,ThietBi,LichSuaChuas,KetQuaSuaChua")] YeuCauSuaChua yeucausuachua)
    {
        if (mayeucau != yeucausuachua.MaYeuCau)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(yeucausuachua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!YeuCauSuaChuaExists(yeucausuachua.MaYeuCau))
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
        return View(yeucausuachua);
    }

    // GET: YEUCAUSUACHUAS/Delete/5
    public async Task<IActionResult> Delete(int? mayeucau)
    {
        if (mayeucau == null)
        {
            return NotFound();
        }

        var yeucausuachua = await _context.YeuCauSuaChua
            .FirstOrDefaultAsync(m => m.MaYeuCau == mayeucau);
        if (yeucausuachua == null)
        {
            return NotFound();
        }

        return View(yeucausuachua);
    }

    // POST: YEUCAUSUACHUAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mayeucau)
    {
        var yeucausuachua = await _context.YeuCauSuaChua.FindAsync(mayeucau);
        if (yeucausuachua != null)
        {
            _context.YeuCauSuaChua.Remove(yeucausuachua);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool YeuCauSuaChuaExists(int? mayeucau)
    {
        return _context.YeuCauSuaChua.Any(e => e.MaYeuCau == mayeucau);
    }
}

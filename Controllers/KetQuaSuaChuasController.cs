// Họ và tên: Nguyễn Trung Kiên
// Mã sinh viên: 23103100022
// Nội dung thực hiện: làm KetQuaSuaChua Controller
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class KetQuaSuaChuasController : Controller
{
    private readonly AppDbContext _context;

    public KetQuaSuaChuasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: KETQUASUACHUAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.KetQuaSuaChua.ToListAsync());
    }

    // GET: KETQUASUACHUAS/Details/5
    public async Task<IActionResult> Details(int? maketqua)
    {
        if (maketqua == null)
        {
            return NotFound();
        }

        var ketquasuachua = await _context.KetQuaSuaChua
            .FirstOrDefaultAsync(m => m.MaKetQua == maketqua);
        if (ketquasuachua == null)
        {
            return NotFound();
        }

        return View(ketquasuachua);
    }

    // GET: KETQUASUACHUAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KETQUASUACHUAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaKetQua,MaYeuCau,NguyenNhan,CachKhacPhuc,ChiPhiLinhKien,ChiPhiNhanCong,KetQua,NgayCapNhat,TongChiPhi,YeuCauSuaChua")] KetQuaSuaChua ketquasuachua)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ketquasuachua);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(ketquasuachua);
    }

    // GET: KETQUASUACHUAS/Edit/5
    public async Task<IActionResult> Edit(int? maketqua)
    {
        if (maketqua == null)
        {
            return NotFound();
        }

        var ketquasuachua = await _context.KetQuaSuaChua.FindAsync(maketqua);
        if (ketquasuachua == null)
        {
            return NotFound();
        }
        return View(ketquasuachua);
    }

    // POST: KETQUASUACHUAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? maketqua, [Bind("MaKetQua,MaYeuCau,NguyenNhan,CachKhacPhuc,ChiPhiLinhKien,ChiPhiNhanCong,KetQua,NgayCapNhat,TongChiPhi,YeuCauSuaChua")] KetQuaSuaChua ketquasuachua)
    {
        if (maketqua != ketquasuachua.MaKetQua)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ketquasuachua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KetQuaSuaChuaExists(ketquasuachua.MaKetQua))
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
        return View(ketquasuachua);
    }

    // GET: KETQUASUACHUAS/Delete/5
    public async Task<IActionResult> Delete(int? maketqua)
    {
        if (maketqua == null)
        {
            return NotFound();
        }

        var ketquasuachua = await _context.KetQuaSuaChua
            .FirstOrDefaultAsync(m => m.MaKetQua == maketqua);
        if (ketquasuachua == null)
        {
            return NotFound();
        }

        return View(ketquasuachua);
    }

    // POST: KETQUASUACHUAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? maketqua)
    {
        var ketquasuachua = await _context.KetQuaSuaChua.FindAsync(maketqua);
        if (ketquasuachua != null)
        {
            _context.KetQuaSuaChua.Remove(ketquasuachua);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KetQuaSuaChuaExists(int? maketqua)
    {
        return _context.KetQuaSuaChua.Any(e => e.MaKetQua == maketqua);
    }
}

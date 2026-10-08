//Họ và tên : Đinh Xuân Hoàng
//Mã sinh viên : 23103100297
//Nội dung thực hiện : Module 2 - Controller thiết bị
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class ThietBiController : Controller
{
    private readonly AppDbContext _context;

    public ThietBiController(AppDbContext context)
    {
        _context = context;
    }

    // GET: THIETBIS
    public async Task<IActionResult> Index()    
    {
        var danhSachThietBi = await _context.ThietBi
            .AsNoTracking()
            .Include(t => t.LoaiThietBi)
            .OrderBy(t => t.MaThietBi)
            .ToListAsync();

        return View(danhSachThietBi);
    }

    // GET: THIETBIS/Details/5
    public async Task<IActionResult> Details(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi
            .AsNoTracking()
            .Include(t => t.LoaiThietBi)
            .FirstOrDefaultAsync(t => t.MaThietBi == mathietbi);

        if (thietbi == null)
        {
            return NotFound();
        }

        return View(thietbi);
    }

    // GET: THIETBIS/Create
    public async Task<IActionResult> Create()
    {
        await NapDanhSachLoaiThietBi();

        return View(new ThietBi());
    }

    // POST: THIETBIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("TenThietBi,MaLoaiThietBi,SoSeri,NhaSanXuat,NgayMua," +
        "HanBaoHanh,DonViQuanLy,ViTriLapDat,MoTaThongSo,GhiChu,TrangThai")]
    ThietBi thietbi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(thietbi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await NapDanhSachLoaiThietBi(thietbi.MaLoaiThietBi);
        return View(thietbi);
    }

    // GET: THIETBIS/Edit/5
    public async Task<IActionResult> Edit(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi.FindAsync(mathietbi);
        if (thietbi == null)
        {
            return NotFound();
        }
        return View(thietbi);
    }

    // POST: THIETBIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mathietbi, [Bind("MaThietBi,TenThietBi, MaLoaiThietBi,SoSeri,NhaSanXuat,NgayMua,HanBaoHanh,DonViQuanLy,ViTriLapDat,GhiChu,TrangThai,LoaiThietBi")] ThietBi thietbi)
    {
        if (mathietbi != thietbi.MaThietBi)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(thietbi);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ThietBiExists(thietbi.MaThietBi))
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
        return View(thietbi);
    }

    // GET: THIETBIS/Delete/5
    public async Task<IActionResult> Delete(int? mathietbi)
    {
        if (mathietbi == null)
        {
            return NotFound();
        }

        var thietbi = await _context.ThietBi
            .FirstOrDefaultAsync(m => m.MaThietBi == mathietbi);
        if (thietbi == null)
        {
            return NotFound();
        }

        return View(thietbi);
    }

    // POST: THIETBIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mathietbi)
    {
        var thietbi = await _context.ThietBi.FindAsync(mathietbi);
        if (thietbi != null)
        {
            _context.ThietBi.Remove(thietbi);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task NapDanhSachLoaiThietBi(int? maLoaiDaChon = null)
    {
        var danhSachLoai = await _context.LoaiThietBi
            .AsNoTracking()
            .OrderBy(loai => loai.TenLoaiThietBi)
            .ToListAsync();
        ViewBag.DanhSachLoaiThietBi = new SelectList(danhSachLoai, "MaLoaiThietBi", "TenLoaiThietBi", maLoaiDaChon);
    }
    private bool ThietBiExists(int? mathietbi)
    {
        return _context.ThietBi.Any(e => e.MaThietBi == mathietbi);
    }
}

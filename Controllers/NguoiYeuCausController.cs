// Họ và tên: Phạm Văn Tuấn
// Mã sinh viên: 23103100250
// Nội dung thực hiện: làm NguoiYeuCau Controller 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Models;

public class NguoiYeuCausController : Controller
{
    private readonly AppDbContext _context;

    public NguoiYeuCausController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NGUOIYEUCAUS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.NguoiYeuCau.ToListAsync());
    }

    // GET: NGUOIYEUCAUS/Details/5
    public async Task<IActionResult> Details(int? manguoiyeucau)
    {
        if (manguoiyeucau == null)
        {
            return NotFound();
        }

        var nguoiyeucau = await _context.NguoiYeuCau
            .FirstOrDefaultAsync(m => m.MaNguoiYeuCau == manguoiyeucau);
        if (nguoiyeucau == null)
        {
            return NotFound();
        }

        return View(nguoiyeucau);
    }

    // GET: NGUOIYEUCAUS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NGUOIYEUCAUS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaNguoiYeuCau,MaTaiKhoan,HoTen,DonVi,ChucVu,SoDienThoai,Email,ViTriLamViec,TrangThai,TaiKhoan,YeuCauSuaChuas")] NguoiYeuCau nguoiyeucau)
    {
        if (ModelState.IsValid)
        {
            _context.Add(nguoiyeucau);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(nguoiyeucau);
    }

    // GET: NGUOIYEUCAUS/Edit/5
    public async Task<IActionResult> Edit(int? manguoiyeucau)
    {
        if (manguoiyeucau == null)
        {
            return NotFound();
        }

        var nguoiyeucau = await _context.NguoiYeuCau.FindAsync(manguoiyeucau);
        if (nguoiyeucau == null)
        {
            return NotFound();
        }
        return View(nguoiyeucau);
    }

    // POST: NGUOIYEUCAUS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? manguoiyeucau, [Bind("MaNguoiYeuCau,MaTaiKhoan,HoTen,DonVi,ChucVu,SoDienThoai,Email,ViTriLamViec,TrangThai,TaiKhoan,YeuCauSuaChuas")] NguoiYeuCau nguoiyeucau)
    {
        if (manguoiyeucau != nguoiyeucau.MaNguoiYeuCau)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(nguoiyeucau);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NguoiYeuCauExists(nguoiyeucau.MaNguoiYeuCau))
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
        return View(nguoiyeucau);
    }

    // GET: NGUOIYEUCAUS/Delete/5
    public async Task<IActionResult> Delete(int? manguoiyeucau)
    {
        if (manguoiyeucau == null)
        {
            return NotFound();
        }

        var nguoiyeucau = await _context.NguoiYeuCau
            .FirstOrDefaultAsync(m => m.MaNguoiYeuCau == manguoiyeucau);
        if (nguoiyeucau == null)
        {
            return NotFound();
        }

        return View(nguoiyeucau);
    }

    // POST: NGUOIYEUCAUS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? manguoiyeucau)
    {
        var nguoiyeucau = await _context.NguoiYeuCau.FindAsync(manguoiyeucau);
        if (nguoiyeucau != null)
        {
            _context.NguoiYeuCau.Remove(nguoiyeucau);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool NguoiYeuCauExists(int? manguoiyeucau)
    {
        return _context.NguoiYeuCau.Any(e => e.MaNguoiYeuCau == manguoiyeucau);
    }
}

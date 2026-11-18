using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeanSceneReservationSystem.Models;
using BeanSceneReservationSystem.Data;

public class AreasController : Controller
{
    private readonly AppDbContext _context;

    public AreasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: AREAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Areas.ToListAsync());
    }

    // GET: AREAS/Details/5
    public async Task<IActionResult> Details(int? areaid)
    {
        if (areaid == null)
        {
            return NotFound();
        }

        var area = await _context.Areas
            .FirstOrDefaultAsync(m => m.AreaId == areaid);
        if (area == null)
        {
            return NotFound();
        }

        return View(area);
    }

    // GET: AREAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AREAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AreaId,AreaName")] Area area)
    {
        if (ModelState.IsValid)
        {
            _context.Add(area);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(area);
    }

    // GET: AREAS/Edit/5
    public async Task<IActionResult> Edit(int? areaid)
    {
        if (areaid == null)
        {
            return NotFound();
        }

        var area = await _context.Areas.FindAsync(areaid);
        if (area == null)
        {
            return NotFound();
        }
        return View(area);
    }

    // POST: AREAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? areaid, [Bind("AreaId,AreaName")] Area area)
    {
        if (areaid != area.AreaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(area);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AreaExists(area.AreaId))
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
        return View(area);
    }

    // GET: AREAS/Delete/5
    public async Task<IActionResult> Delete(int? areaid)
    {
        if (areaid == null)
        {
            return NotFound();
        }

        var area = await _context.Areas
            .FirstOrDefaultAsync(m => m.AreaId == areaid);
        if (area == null)
        {
            return NotFound();
        }

        return View(area);
    }

    // POST: AREAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? areaid)
    {
        var area = await _context.Areas.FindAsync(areaid);
        if (area != null)
        {
            _context.Areas.Remove(area);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AreaExists(int? areaid)
    {
        return _context.Areas.Any(e => e.AreaId == areaid);
    }
}

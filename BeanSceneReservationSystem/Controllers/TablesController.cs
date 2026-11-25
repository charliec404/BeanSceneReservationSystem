using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin,Manager")]
public class TablesController : Controller
{
    private readonly AppDbContext _context;

    public TablesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TABLES
    public async Task<IActionResult> Index()
    {
        var tables = await _context.Tables
            .Include(t => t.Area)
            .ToListAsync();

        return View(tables);
    }

    // GET: TABLES/Create
    public IActionResult Create()
    {
        ViewBag.Areas = new SelectList(_context.Areas, "AreaId", "AreaName");
        return View();
    }

    // POST: TABLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TableId,TableNumber,AreaId")] Table table)
    {
        if (ModelState.IsValid)
        {
            _context.Add(table);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Areas = new SelectList(_context.Areas, "AreaId", "AreaName", table.AreaId);
        
        return View(table);
    }

    // GET: TABLES/Edit/5
    public async Task<IActionResult> Edit(int? tableid)
    {
        if (tableid == null)
        {
            return NotFound();
        }

        var table = await _context.Tables.FindAsync(tableid);
        if (table == null)
        {
            return NotFound();
        }

        ViewBag.Areas = new SelectList(_context.Areas, "AreaId", "AreaName", table.AreaId);

        return View(table);
    }

    // POST: TABLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? tableid, [Bind("TableId,TableNumber,AreaId,Area")] Table table)
    {
        if (tableid != table.TableId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(table);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TableExists(table.TableId))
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

        ViewBag.Areas = new SelectList(_context.Areas, "AreaId", "AreaName", table.AreaId);

        return View(table);
    }

    // GET: TABLES/Delete/5
    public async Task<IActionResult> Delete(int? tableid)
    {
        if (tableid == null)
        {
            return NotFound();
        }

        var table = await _context.Tables
            .Include(t => t.Area)
            .FirstOrDefaultAsync(m => m.TableId == tableid);
        
        if (table == null)
        {
            return NotFound();
        }

        return View(table);
    }

    // POST: TABLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? tableid)
    {
        var table = await _context.Tables.FindAsync(tableid);
        if (table != null)
        {
            _context.Tables.Remove(table);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TableExists(int? tableid)
    {
        return _context.Tables.Any(e => e.TableId == tableid);
    }
}

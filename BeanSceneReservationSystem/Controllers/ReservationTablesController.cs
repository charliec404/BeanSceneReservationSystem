using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin, Manager")]
public class ReservationTablesController : Controller
{
    private readonly AppDbContext _context;

    public ReservationTablesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: RESERVATIONTABLES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ReservationTables.ToListAsync());
    }

    // GET: RESERVATIONTABLES/Details/5
    public async Task<IActionResult> Details(int? reservationtableid)
    {
        if (reservationtableid == null)
        {
            return NotFound();
        }

        var reservationtable = await _context.ReservationTables
            .FirstOrDefaultAsync(m => m.ReservationTableId == reservationtableid);
        if (reservationtable == null)
        {
            return NotFound();
        }

        return View(reservationtable);
    }

    // GET: RESERVATIONTABLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: RESERVATIONTABLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ReservationTableId,ReservationId,Reservation,TableId,Table")] ReservationTable reservationtable)
    {
        if (ModelState.IsValid)
        {
            _context.Add(reservationtable);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(reservationtable);
    }

    // GET: RESERVATIONTABLES/Edit/5
    public async Task<IActionResult> Edit(int? reservationtableid)
    {
        if (reservationtableid == null)
        {
            return NotFound();
        }

        var reservationtable = await _context.ReservationTables.FindAsync(reservationtableid);
        if (reservationtable == null)
        {
            return NotFound();
        }
        return View(reservationtable);
    }

    // POST: RESERVATIONTABLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? reservationtableid, [Bind("ReservationTableId,ReservationId,Reservation,TableId,Table")] ReservationTable reservationtable)
    {
        if (reservationtableid != reservationtable.ReservationTableId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reservationtable);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservationTableExists(reservationtable.ReservationTableId))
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
        return View(reservationtable);
    }

    // GET: RESERVATIONTABLES/Delete/5
    public async Task<IActionResult> Delete(int? reservationtableid)
    {
        if (reservationtableid == null)
        {
            return NotFound();
        }

        var reservationtable = await _context.ReservationTables
            .FirstOrDefaultAsync(m => m.ReservationTableId == reservationtableid);
        if (reservationtable == null)
        {
            return NotFound();
        }

        return View(reservationtable);
    }

    // POST: RESERVATIONTABLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? reservationtableid)
    {
        var reservationtable = await _context.ReservationTables.FindAsync(reservationtableid);
        if (reservationtable != null)
        {
            _context.ReservationTables.Remove(reservationtable);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ReservationTableExists(int? reservationtableid)
    {
        return _context.ReservationTables.Any(e => e.ReservationTableId == reservationtableid);
    }
}

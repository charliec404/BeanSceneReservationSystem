using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BeanSceneReservationSystem.Models;
using BeanSceneReservationSystem.Data;

public class SittingsController : Controller
{
    private readonly AppDbContext _context;

    public SittingsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: SITTINGS
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Sittings.ToListAsync());
    }

    // GET: SITTINGS/Details/5
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> Details(int? sittingid)
    {
        if (sittingid == null)
        {
            return NotFound();
        }

        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(m => m.SittingId == sittingid);
        if (sitting == null)
        {
            return NotFound();
        }

        return View(sitting);
    }

    // GET: SITTINGS/Create
    [Authorize(Roles = "Admin, Manager")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: SITTINGS/Create
    [Authorize(Roles = "Admin, Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SittingId,SittingType,SittingDate,StartTime,EndTime,Capacity,isClosed")] Sitting sitting)
    {
        ModelState.Remove("SittingDate");
        ModelState.Remove("StartTime");
        ModelState.Remove("EndTime");
        ModelState.Remove("Capacity");

        ValidateSitting(sitting);

        if (ModelState.IsValid)
        {
            _context.Add(sitting);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(sitting);
    }

    // GET: SITTINGS/Edit/5
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> Edit(int? sittingid)
    {
        if (sittingid == null)
        {
            return NotFound();
        }

        var sitting = await _context.Sittings.FindAsync(sittingid);
        if (sitting == null)
        {
            return NotFound();
        }
        return View(sitting);
    }

    // POST: SITTINGS/Edit/5
    [Authorize(Roles = "Admin, Manager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? sittingid, [Bind("SittingId,SittingType,SittingDate,StartTime,EndTime,Capacity,isClosed")] Sitting sitting)
    {
        if (sittingid != sitting.SittingId)
        {
            return NotFound();
        }
        
        ModelState.Remove("SittingDate");
        ModelState.Remove("StartTime");
        ModelState.Remove("EndTime");
        ModelState.Remove("Capacity");

        ValidateSitting(sitting);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sitting);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SittingExists(sitting.SittingId))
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

        return View(sitting);
    }

    // GET: SITTINGS/Delete/5
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> Delete(int? sittingid)
    {
        if (sittingid == null)
        {
            return NotFound();
        }

        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(m => m.SittingId == sittingid);
        if (sitting == null)
        {
            return NotFound();
        }

        return View(sitting);
    }

    // POST: SITTINGS/Delete/5
    [Authorize(Roles = "Admin, Manager")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? sittingid)
    {
        var sitting = await _context.Sittings.FindAsync(sittingid);
        if (sitting != null)
        {
            _context.Sittings.Remove(sitting);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SittingExists(int? sittingid)
    {
        return _context.Sittings.Any(e => e.SittingId == sittingid);
    }

    private void ValidateSitting(Sitting sitting)
    {
        // Check that a date has been selected
        if (sitting.SittingDate == default)
        {
            ModelState.AddModelError("SittingDate", "Please select a date.");
        }
        // Check that the date is not in the past
        else if (sitting.SittingDate < DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError("SittingDate", "The sitting date cannot be in the past.");
        }

        // Check that a start time has been selected
        if (sitting.StartTime == default)
        {
            ModelState.AddModelError("StartTime", "Please select a start time.");
        }

        // Check that an end time has been selected
        if (sitting.EndTime == default)
        {
            ModelState.AddModelError("EndTime", "Please select an end time.");
        }
        // Check that the end time is later than the start time
        else if (sitting.EndTime <= sitting.StartTime)
        {
            ModelState.AddModelError("EndTime", "End time must be later than start time.");
        }
        // Check that the guest capacity has been entered and is valid
        if (sitting.Capacity == 0)
        {
            ModelState.AddModelError("Capacity", "Please enter a guest capacity.");
        }
        else if (sitting.Capacity < 1 || sitting.Capacity > 100)
        {
            ModelState.AddModelError("Capacity", "Capacity must be between 1 and 100.");
        }
    }
}
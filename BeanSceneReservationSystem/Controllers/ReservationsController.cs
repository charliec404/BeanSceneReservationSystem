using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ReservationsController : Controller
{
    private readonly AppDbContext _context;

    public ReservationsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: RESERVATIONS
    public async Task<IActionResult> Index()
    {
        var reservations = await _context.Reservations
            .Include(r => r.Sitting)
            .ToListAsync();

        return View(reservations);
    }

    // GET: RESERVATIONS/Details/5
    public async Task<IActionResult> Details(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Sitting)
            .FirstOrDefaultAsync(m => m.ReservationId == reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // GET: RESERVATIONS/Create
    public IActionResult Create()
    {
        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType"
        );

        return View();
    }

    // POST: RESERVATIONS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ReservationId,FirstName,LastName,Email,PhoneNumber,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes,ReservationStatus")] Reservation reservation)
    {
        if (ModelState.IsValid)
        {
            _context.Add(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType",
            reservation.SittingId
        );

        return View(reservation);
    }

    // GET: RESERVATIONS/Edit/5
    public async Task<IActionResult> Edit(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .FindAsync(reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType",
            reservation.SittingId
        );

        return View(reservation);
    }

    // POST: RESERVATIONS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? reservationid, [Bind("ReservationId,FirstName,LastName,Email,PhoneNumber,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes,ReservationStatus")] Reservation reservation)
    {
        if (reservationid != reservation.ReservationId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reservation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservationExists(reservation.ReservationId))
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

        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType",
            reservation.SittingId
        );

        return View(reservation);
    }

    // GET: RESERVATIONS/Delete/5
    public async Task<IActionResult> Delete(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Sitting)
            .FirstOrDefaultAsync(m => m.ReservationId == reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // POST: RESERVATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? reservationid)
    {
        var reservation = await _context.Reservations.FindAsync(reservationid);

        if (reservation != null)
        {
            _context.Reservations.Remove(reservation);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool ReservationExists(int? reservationid)
    {
        return _context.Reservations.Any(e => e.ReservationId == reservationid);
    }
}
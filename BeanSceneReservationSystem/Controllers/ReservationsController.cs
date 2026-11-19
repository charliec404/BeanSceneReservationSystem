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
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table)
                    .ThenInclude(t => t.Area)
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
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table)
                    .ThenInclude(t => t.Area)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // GET: RESERVATIONS/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType"
        );

        ViewBag.Tables = await _context.Tables
            .Include(t => t.Area)
            .OrderBy(t => t.AreaId)
            .ThenBy(t => t.TableNumber)
            .ToListAsync();

        return View();
    }



    // POST: RESERVATIONS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ReservationId,FirstName,LastName,Email,PhoneNumber,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes,ReservationStatus")] Reservation reservation,
        int[] selectedTableIds)
    {
        if (selectedTableIds == null || selectedTableIds.Length == 0)
        {
            ModelState.AddModelError("", "Please select at least one table.");
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => selectedTableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != selectedTableIds.Distinct().Count())
            {
                ModelState.AddModelError("", "One or more selected tables are invalid.");
            }
            else
            {
                var sitting = await _context.Sittings
                    .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

                if (sitting == null)
                {
                    ModelState.AddModelError("", "The selected sitting is invalid.");
                }
                else
                {
                    var newStartTime = reservation.ReservationTime;
                    var newEndTime = newStartTime.AddMinutes(reservation.DurationMins);

                    var existingAssignments = await _context.ReservationTables
                        .Include(rt => rt.Reservation)
                            .ThenInclude(r => r!.Sitting)
                        .Where(rt =>
                            selectedTables.Contains(rt.TableId) &&
                            rt.Reservation != null &&
                            rt.Reservation.Sitting != null &&
                            rt.Reservation.Sitting.SittingDate == sitting.SittingDate &&
                            rt.Reservation.ReservationStatus != "Cancelled")
                        .Select(rt => new
                        {
                            rt.TableId,
                            rt.Reservation!.ReservationTime,
                            rt.Reservation.DurationMins
                        })
                        .ToListAsync();

                    bool hasConflict = existingAssignments.Any(existing =>
                        existing.ReservationTime < newEndTime &&
                        existing.ReservationTime.AddMinutes(existing.DurationMins) > newStartTime
                    );

                    if (hasConflict)
                    {
                        ModelState.AddModelError(
                            "",
                            "One or more selected tables are already booked during this time."
                        );
                    }
                    else
                    {
                        _context.Reservations.Add(reservation);
                        await _context.SaveChangesAsync();

                        foreach (var tableId in selectedTables)
                        {
                            _context.ReservationTables.Add(new ReservationTable
                            {
                                ReservationId = reservation.ReservationId,
                                TableId = tableId
                            });
                        }

                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                }
            }
        }

        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType",
            reservation.SittingId
        );

        ViewBag.Tables = await _context.Tables
            .Include(t => t.Area)
            .OrderBy(t => t.AreaId)
            .ThenBy(t => t.TableNumber)
            .ToListAsync();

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
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table)
                    .ThenInclude(t => t.Area)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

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

        ViewBag.Tables = await _context.Tables
            .Include(t => t.Area)
            .OrderBy(t => t.AreaId)
            .ThenBy(t => t.TableNumber)
            .ToListAsync();

        return View(reservation);
    }


    // POST: RESERVATIONS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int reservationid,
        [Bind("ReservationId,FirstName,LastName,Email,PhoneNumber,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes,ReservationStatus")] Reservation reservation,
        int[] selectedTableIds)
    {
        if (reservationid != reservation.ReservationId)
        {
            return NotFound();
        }

        if (selectedTableIds == null || selectedTableIds.Length == 0)
        {
            ModelState.AddModelError("", "Please select at least one table.");
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => selectedTableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != selectedTableIds.Distinct().Count())
            {
                ModelState.AddModelError("", "One or more selected tables are invalid.");
            }
            else
            {
                var sitting = await _context.Sittings
                    .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

                if (sitting == null)
                {
                    ModelState.AddModelError("", "The selected sitting is invalid.");
                }
                else
                {
                    var newStartTime = reservation.ReservationTime;
                    var newEndTime = newStartTime.AddMinutes(reservation.DurationMins);

                    var existingAssignments = await _context.ReservationTables
                        .Include(rt => rt.Reservation)
                            .ThenInclude(r => r!.Sitting)
                        .Where(rt =>
                            selectedTables.Contains(rt.TableId) &&
                            rt.ReservationId != reservationid &&
                            rt.Reservation != null &&
                            rt.Reservation.Sitting != null &&
                            rt.Reservation.Sitting.SittingDate == sitting.SittingDate &&
                            rt.Reservation.ReservationStatus != "Cancelled")
                        .Select(rt => new
                        {
                            rt.TableId,
                            rt.Reservation!.ReservationTime,
                            rt.Reservation.DurationMins
                        })
                        .ToListAsync();

                    bool hasConflict = existingAssignments.Any(existing =>
                        existing.ReservationTime < newEndTime &&
                        existing.ReservationTime.AddMinutes(existing.DurationMins) > newStartTime
                    );

                    if (hasConflict)
                    {
                        ModelState.AddModelError(
                            "",
                            "One or more selected tables are already booked during this time."
                        );
                    }
                    else
                    {
                        var existingReservation = await _context.Reservations
                            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

                        if (existingReservation == null)
                        {
                            return NotFound();
                        }

                        existingReservation.FirstName = reservation.FirstName;
                        existingReservation.LastName = reservation.LastName;
                        existingReservation.Email = reservation.Email;
                        existingReservation.PhoneNumber = reservation.PhoneNumber;
                        existingReservation.SittingId = reservation.SittingId;
                        existingReservation.ReservationTime = reservation.ReservationTime;
                        existingReservation.DurationMins = reservation.DurationMins;
                        existingReservation.NumOfGuests = reservation.NumOfGuests;
                        existingReservation.ReservationSource = reservation.ReservationSource;
                        existingReservation.AdditionalNotes = reservation.AdditionalNotes;
                        existingReservation.ReservationStatus = reservation.ReservationStatus;

                        var oldAssignments = await _context.ReservationTables
                            .Where(rt => rt.ReservationId == reservationid)
                            .ToListAsync();

                        _context.ReservationTables.RemoveRange(oldAssignments);

                        foreach (var tableId in selectedTables)
                        {
                            _context.ReservationTables.Add(new ReservationTable
                            {
                                ReservationId = reservationid,
                                TableId = tableId
                            });
                        }

                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                }
            }
        }

        ViewBag.Sittings = new SelectList(
            _context.Sittings,
            "SittingId",
            "SittingType",
            reservation.SittingId
        );

        ViewBag.Tables = await _context.Tables
            .Include(t => t.Area)
            .OrderBy(t => t.AreaId)
            .ThenBy(t => t.TableNumber)
            .ToListAsync();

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
    public async Task<IActionResult> DeleteConfirmed(int reservationid)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

        if (reservation != null)
        {
            var existingAssignments = await _context.ReservationTables
                .Where(rt => rt.ReservationId == reservationid)
                .ToListAsync();

            _context.ReservationTables.RemoveRange(existingAssignments);

            _context.Reservations.Remove(reservation);

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
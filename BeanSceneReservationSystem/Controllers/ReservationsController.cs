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
        await LoadFormData();

        return View();
    }

    // POST: RESERVATIONS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,Email,PhoneNumber,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes")] Reservation reservation,
        int[] selectedTableIds)
    {
        reservation.ReservationStatus = "Pending";

        // Get the selected sitting
        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

        // Remove automatic validation errors
        ModelState.Remove("SittingId");
        ModelState.Remove("ReservationTime");
        ModelState.Remove("DurationMins");
        ModelState.Remove("NumOfGuests");

        // Validate the reservation details
        ValidateReservation(reservation, sitting);

        // Check that at least one table has been selected
        if (selectedTableIds == null || selectedTableIds.Length == 0)
        {
            ModelState.AddModelError(
                "SelectedTableIds",
                "Please select at least one table."
            );
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => selectedTableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != selectedTableIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    "SelectedTableIds",
                    "One or more selected tables are invalid."
                );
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
                        rt.Reservation.Sitting.SittingDate == sitting!.SittingDate &&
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
                        "SelectedTableIds",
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

        await LoadFormData(reservation.SittingId);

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

        await LoadFormData(reservation.SittingId);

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

        // Get the selected sitting
        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

        // Remove automatic validation errors
        ModelState.Remove("SittingId");
        ModelState.Remove("ReservationTime");
        ModelState.Remove("DurationMins");
        ModelState.Remove("NumOfGuests");

        // Validate the reservation details
        ValidateReservation(reservation, sitting);

        // Check that at least one table has been selected
        if (selectedTableIds == null || selectedTableIds.Length == 0)
        {
            ModelState.AddModelError(
                "SelectedTableIds",
                "Please select at least one table."
            );
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => selectedTableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != selectedTableIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    "SelectedTableIds",
                    "One or more selected tables are invalid."
                );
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
                        rt.Reservation.Sitting.SittingDate == sitting!.SittingDate &&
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
                        "SelectedTableIds",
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

        await LoadFormData(reservation.SittingId);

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

    // VALIDATE RESERVATION DETAILS
    private void ValidateReservation(Reservation reservation, Sitting? sitting)
    {
        // Check that a sitting has been selected
        if (reservation.SittingId <= 0 || sitting == null)
        {
            ModelState.AddModelError("SittingId", "Please select a valid sitting.");
        }
        else
        {
            // Check that the selected sitting is not closed
            if (sitting.isClosed)
            {
                ModelState.AddModelError("SittingId", "The selected sitting is closed.");
            }
        }

        // Check that a reservation time has been selected
        if (reservation.ReservationTime == default)
        {
            ModelState.AddModelError("ReservationTime", "Please select a reservation time.");
        }
        // Check that the reservation time is within the sitting hours
        else if (sitting != null &&
                 (reservation.ReservationTime < sitting.StartTime ||
                  reservation.ReservationTime >= sitting.EndTime))
        {
            ModelState.AddModelError("ReservationTime", "Reservation time must be within the sitting hours.");
        }

        // Check that a reservation duration has been entered
        if (reservation.DurationMins == 0)
        {
            ModelState.AddModelError("DurationMins", "Please enter a reservation duration.");
        }
        // Check that the reservation duration is within the allowed range
        else if (reservation.DurationMins < 1 || reservation.DurationMins > 1440)
        {
            ModelState.AddModelError("DurationMins", "Duration must be between 1 and 1440 minutes.");
        }
        // Check that the reservation does not exceed the sitting end time
        else if (sitting != null &&
                 reservation.ReservationTime >= sitting.StartTime &&
                 reservation.ReservationTime < sitting.EndTime &&
                 TimeSpan.FromMinutes(reservation.DurationMins) >
                 sitting.EndTime - reservation.ReservationTime)
        {
            ModelState.AddModelError("DurationMins", "Reservation duration cannot exceed the sitting end time.");
        }

        // Check that the number of guests has been entered
        if (reservation.NumOfGuests == 0)
        {
            ModelState.AddModelError("NumOfGuests", "Please enter the number of guests.");
        }
        // Check that the number of guests is within the allowed range
        else if (reservation.NumOfGuests < 1 || reservation.NumOfGuests > 100)
        {
            ModelState.AddModelError("NumOfGuests", "Number of guests must be between 1 and 100.");
        }
    }

    // LOAD SITTINGS AND TABLES FOR CREATE AND EDIT
    private async Task LoadFormData(int? selectedSittingId = null)
    {
        var sittings = await _context.Sittings
            .OrderBy(s => s.SittingDate)
            .ThenBy(s => s.StartTime)
            .ToListAsync();

        ViewBag.Sittings = sittings.Select(s => new SelectListItem
        {
            Value = s.SittingId.ToString(),
            Text = $"{s.SittingDate:dd/MM/yyyy} - {s.StartTime:HH:mm} to {s.EndTime:HH:mm} - {s.SittingType}",
            Selected = s.SittingId == selectedSittingId
        }).ToList();

        var tables = await _context.Tables
            .Include(t => t.Area)
            .ToListAsync();

        ViewBag.Tables = tables
            .OrderBy(t => t.AreaId)
            .ThenBy(t => int.Parse(t.TableNumber.Substring(1)))
            .ToList();
    }
}
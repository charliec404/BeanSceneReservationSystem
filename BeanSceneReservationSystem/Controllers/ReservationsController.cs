using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class ReservationsController : Controller
{
    private readonly AppDbContext _context;

    public ReservationsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: RESERVATIONS
    [Authorize(Roles = "Admin, Manager, Staff")]
    public async Task<IActionResult> Index(string searchString)
    {
        // Get all reservations
        var reservations = _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table!)
                    .ThenInclude(t => t.Area)
            .AsQueryable();

        // Search reservations if a search term was entered
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();

            int? reservationId = int.TryParse(searchString, out int id)
                ? id
                : null;

            reservations = reservations.Where(r =>
                (reservationId.HasValue && r.ReservationId == reservationId.Value) ||
                (r.Customer != null && r.Customer.FirstName != null && r.Customer.FirstName.Contains(searchString)) ||
                (r.Customer != null && r.Customer.LastName != null && r.Customer.LastName.Contains(searchString)) ||
                (r.Customer != null && r.Customer.Email != null && r.Customer.Email.Contains(searchString)) ||
                (r.ReservationStatus != null && r.ReservationStatus.Contains(searchString))
            );
        }

        // Keep the search term in the page
        ViewData["CurrentFilter"] = searchString;

        return View(await reservations.ToListAsync());
    }

    // GET: RESERVATIONS/MyReservations
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> MyReservations(string searchString)
    {
        // Get the logged-in Member's user ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Get only reservations belonging to this Member
        var reservations = _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table!)
                    .ThenInclude(t => t.Area)
            .Where(r => r.Customer != null && r.Customer.UserId == userId);

        // Search the Member's reservations
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();

            int? reservationId = int.TryParse(searchString, out int id)
                ? id
                : null;

            reservations = reservations.Where(r =>
                (reservationId.HasValue && r.ReservationId == reservationId.Value) ||
                (r.Customer != null && r.Customer.FirstName != null && r.Customer.FirstName.Contains(searchString)) ||
                (r.Customer != null && r.Customer.LastName != null && r.Customer.LastName.Contains(searchString)) ||
                (r.Customer != null && r.Customer.Email != null && r.Customer.Email.Contains(searchString)) ||
                (r.ReservationStatus != null && r.ReservationStatus.Contains(searchString))
            );
        }

        // Keep the search term in the page
        ViewData["CurrentFilter"] = searchString;

        return View(await reservations.ToListAsync());
    }

    // GET: RESERVATIONS/Confirmation
    [AllowAnonymous]
    public IActionResult Confirmation()
    {
        return View();
    }

    // GET: RESERVATIONS/Details/5
    [Authorize(Roles = "Admin, Manager, Staff")]
    public async Task<IActionResult> Details(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table!)
                    .ThenInclude(t => t.Area)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    [AllowAnonymous]
    // GET: RESERVATIONS/Create
    public async Task<IActionResult> Create()
    {
        await LoadFormData();

        var reservation = new Reservation
        {
            Customer = new Customer()
        };

        return View(reservation);
    }

    // POST: RESERVATIONS/Create
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes")] Reservation reservation,
        Customer customer,
        int[]? selectedTableIds)
    {
        reservation.ReservationStatus = "Pending";

        // Use an empty array if no table IDs were submitted
        var tableIds = selectedTableIds ?? Array.Empty<int>();

        // Get the selected sitting
        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

        // Remove automatic validation errors
        ModelState.Remove("SittingId");
        ModelState.Remove("ReservationTime");
        ModelState.Remove("DurationMins");
        ModelState.Remove("NumOfGuests");
        ModelState.Remove("Customer");

        // Validate reservation details
        ValidateReservation(reservation, sitting);

        // Check that at least one table has been selected
        if (tableIds.Length == 0)
        {
            ModelState.AddModelError(
                "SelectedTableIds",
                "Please select at least one table."
            );
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => tableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != tableIds.Distinct().Count())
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
                    // BEGIN DATABASE TRANSACTION
                    await using var transaction =
                        await _context.Database.BeginTransactionAsync();

                    try
                    {
                        // Check whether the person is a logged-in Member
                        if (User.IsInRole("Member"))
                        {
                            // Get the logged-in Member's user ID
                            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                            // Look for an existing Customer record
                            var existingCustomer = await _context.Customers
                                .FirstOrDefaultAsync(c => c.UserId == userId);

                            if (existingCustomer == null)
                            {
                                // Create a Customer record linked to the Member
                                customer.UserId = userId;

                                _context.Customers.Add(customer);
                                await _context.SaveChangesAsync();

                                reservation.CustomerId = customer.CustomerId;
                            }
                            else
                            {
                                // Update existing Customer details
                                existingCustomer.FirstName = customer.FirstName;
                                existingCustomer.LastName = customer.LastName;
                                existingCustomer.Email = customer.Email;
                                existingCustomer.PhoneNumber = customer.PhoneNumber;

                                reservation.CustomerId = existingCustomer.CustomerId;
                            }
                        }
                        else
                        {
                            // Guests receive a new Customer record
                            _context.Customers.Add(customer);
                            await _context.SaveChangesAsync();

                            reservation.CustomerId = customer.CustomerId;
                        }

                        // Save the reservation
                        _context.Reservations.Add(reservation);
                        await _context.SaveChangesAsync();

                        // Save selected table assignments
                        foreach (var tableId in selectedTables)
                        {
                            _context.ReservationTables.Add(new ReservationTable
                            {
                                ReservationId = reservation.ReservationId,
                                TableId = tableId
                            });
                        }

                        await _context.SaveChangesAsync();

                        // COMMIT TRANSACTION
                        await transaction.CommitAsync();

                        // Redirect based on the user's role
                        if (User.IsInRole("Member"))
                        {
                            return RedirectToAction(nameof(MyReservations));
                        }

                        if (User.Identity?.IsAuthenticated == true)
                        {
                            return RedirectToAction(nameof(Index));
                        }

                        return RedirectToAction(nameof(Confirmation));
                    }
                    catch (Exception)
                    {
                        // ROLLBACK TRANSACTION
                        await transaction.RollbackAsync();

                        ModelState.AddModelError(
                            string.Empty,
                            "An error occurred while creating the reservation. No changes were saved."
                        );
                    }
                }
            }
        }

        reservation.Customer = customer;

        await LoadFormData(reservation.SittingId);

        return View(reservation);
    }

    // GET: RESERVATIONS/Edit/5
    [Authorize(Roles = "Admin, Manager, Staff")]
    public async Task<IActionResult> Edit(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table!)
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
    [Authorize(Roles = "Admin, Manager, Staff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int reservationid,
        [Bind("ReservationId,SittingId,ReservationTime,DurationMins,NumOfGuests,ReservationSource,AdditionalNotes,ReservationStatus,RowVersion")] Reservation reservation,
        Customer customer,
        int[]? selectedTableIds)
    {
        if (reservationid != reservation.ReservationId)
        {
            return NotFound();
        }

        // Use an empty array if no table IDs were submitted
        var tableIds = selectedTableIds ?? Array.Empty<int>();

        // Get the selected sitting
        var sitting = await _context.Sittings
            .FirstOrDefaultAsync(s => s.SittingId == reservation.SittingId);

        // Remove automatic validation errors
        ModelState.Remove("SittingId");
        ModelState.Remove("ReservationTime");
        ModelState.Remove("DurationMins");
        ModelState.Remove("NumOfGuests");
        ModelState.Remove("Customer");

        // Validate reservation details
        ValidateReservation(reservation, sitting);

        // Check that at least one table has been selected
        if (tableIds.Length == 0)
        {
            ModelState.AddModelError(
                "SelectedTableIds",
                "Please select at least one table."
            );
        }

        if (ModelState.IsValid)
        {
            var selectedTables = await _context.Tables
                .Where(t => tableIds.Contains(t.TableId))
                .Select(t => t.TableId)
                .ToListAsync();

            if (selectedTables.Count != tableIds.Distinct().Count())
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
                        .Include(r => r.Customer)
                        .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

                    if (existingReservation == null)
                    {
                        return NotFound();
                    }

                    var existingCustomer = existingReservation.Customer;

                    if (existingCustomer == null)
                    {
                        return NotFound();
                    }

                    // Check whether another user changed this reservation.
                    _context.Entry(existingReservation)
                        .Property(r => r.RowVersion)
                        .OriginalValue = reservation.RowVersion;

                    // Update the existing customer
                    existingCustomer.FirstName = customer.FirstName;
                    existingCustomer.LastName = customer.LastName;
                    existingCustomer.Email = customer.Email;
                    existingCustomer.PhoneNumber = customer.PhoneNumber;

                    // Update reservation details
                    existingReservation.SittingId = reservation.SittingId;
                    existingReservation.ReservationTime = reservation.ReservationTime;
                    existingReservation.DurationMins = reservation.DurationMins;
                    existingReservation.NumOfGuests = reservation.NumOfGuests;
                    existingReservation.ReservationSource = reservation.ReservationSource;
                    existingReservation.AdditionalNotes = reservation.AdditionalNotes;
                    existingReservation.ReservationStatus = reservation.ReservationStatus;

                    // Replace old table assignments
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

                    try
                    {
                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "This reservation was changed by another user. Your changes were not saved. Please reload the reservation and try again."
                        );

                        reservation.Customer = customer;

                        await LoadFormData(reservation.SittingId);

                        return View(reservation);
                    }
                }
            }
        }

        reservation.Customer = customer;

        await LoadFormData(reservation.SittingId);

        return View(reservation);
    }

    // GET: RESERVATIONS/Delete/5
    [Authorize(Roles = "Admin, Manager, Staff")]
    public async Task<IActionResult> Delete(int? reservationid)
    {
        if (reservationid == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Sitting)
            .Include(r => r.ReservationTables)
                .ThenInclude(rt => rt.Table!)
                    .ThenInclude(t => t.Area)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationid);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // POST: RESERVATIONS/Delete/5
    [Authorize(Roles = "Admin, Manager, Staff")]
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

            // Delete the reservation, but keep the customer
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
        else if (sitting.isClosed)
        {
            ModelState.AddModelError("SittingId", "The selected sitting is closed.");
        }

        // Check reservation time
        if (reservation.ReservationTime == default)
        {
            ModelState.AddModelError("ReservationTime", "Please select a reservation time.");
        }
        else if (sitting != null &&
                 (reservation.ReservationTime < sitting.StartTime ||
                  reservation.ReservationTime >= sitting.EndTime))
        {
            ModelState.AddModelError("ReservationTime", "Reservation time must be within the sitting hours.");
        }

        // Check reservation duration
        if (reservation.DurationMins == 0)
        {
            ModelState.AddModelError("DurationMins", "Please enter a reservation duration.");
        }
        else if (reservation.DurationMins < 1 || reservation.DurationMins > 1440)
        {
            ModelState.AddModelError("DurationMins", "Duration must be between 1 and 1440 minutes.");
        }
        else if (sitting != null &&
                 reservation.ReservationTime >= sitting.StartTime &&
                 reservation.ReservationTime < sitting.EndTime &&
                 TimeSpan.FromMinutes(reservation.DurationMins) >
                 sitting.EndTime - reservation.ReservationTime)
        {
            ModelState.AddModelError("DurationMins", "Reservation duration cannot exceed the sitting end time.");
        }

        // Check number of guests
        if (reservation.NumOfGuests == 0)
        {
            ModelState.AddModelError("NumOfGuests", "Please enter the number of guests.");
        }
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
            .ThenBy(t =>
            {
                if (!string.IsNullOrEmpty(t.TableNumber) &&
                    int.TryParse(t.TableNumber.Substring(1), out var tableNumber))
                {
                    return tableNumber;
                }

                return 0;
            })
            .ToList();
    }
}
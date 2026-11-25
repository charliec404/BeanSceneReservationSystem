using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeanSceneReservationSystem.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateOnly? fromDate,
            DateOnly? toDate)
        {
            // Get all reservations
            var reservations = _context.Reservations
                .Include(r => r.Sitting)
                .AsQueryable();

            // Apply the starting date filter
            if (fromDate.HasValue)
            {
                reservations = reservations.Where(r =>
                    r.Sitting != null &&
                    r.Sitting.SittingDate >= fromDate.Value);
            }

            // Apply the ending date filter
            if (toDate.HasValue)
            {
                reservations = reservations.Where(r =>
                    r.Sitting != null &&
                    r.Sitting.SittingDate <= toDate.Value);
            }

            // Retrieve the filtered reservations
            var reservationList = await reservations.ToListAsync();

            // Create the reporting ViewModel
            var report = new ReportsViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,

                TotalReservations = reservationList.Count,

                TotalGuests = reservationList
                    .Sum(r => r.NumOfGuests),

                PendingReservations = reservationList
                    .Count(r => r.ReservationStatus == "Pending"),

                ConfirmedReservations = reservationList
                    .Count(r => r.ReservationStatus == "Confirmed"),

                CancelledReservations = reservationList
                    .Count(r => r.ReservationStatus == "Cancelled"),

                SeatedReservations = reservationList
                    .Count(r => r.ReservationStatus == "Seated"),

                CompletedReservations = reservationList
                    .Count(r => r.ReservationStatus == "Completed")
            };

            return View(report);
        }
    }
}
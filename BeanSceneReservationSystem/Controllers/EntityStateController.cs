using BeanSceneReservationSystem.Data;
using BeanSceneReservationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeanSceneReservationSystem.Controllers
{
    public class EntityStatesController : Controller
    {
        private readonly AppDbContext _context;

        public EntityStatesController(AppDbContext context)
        {
            _context = context;
        }

        // Display the Entity State Management menu
        public IActionResult Index()
        {
            return View();
        }

        // Demonstrate an attached entity
        public async Task<IActionResult> AttachedDemo()
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                return NotFound("No reservations found.");
            }

            ViewBag.BeforeState = _context.Entry(reservation).State;
            ViewBag.BeforeStatus = reservation.ReservationStatus;

            reservation.ReservationStatus = "Confirmed";

            ViewBag.AfterState = _context.Entry(reservation).State;
            ViewBag.AfterStatus = reservation.ReservationStatus;

            // Do not save the change to the database
            _context.Entry(reservation).State = EntityState.Unchanged;

            return View(reservation);
        }

        // Demonstrate a detached entity
        public async Task<IActionResult> DetachedDemo()
        {
            var reservation = await _context.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                return NotFound("No reservations found.");
            }

            reservation.ReservationStatus = "Confirmed";

            ViewBag.State = _context.Entry(reservation).State;

            return View(reservation);
        }

        // Demonstrate reattaching a detached entity
        public async Task<IActionResult> ReattachDemo()
        {
            var reservation = await _context.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                return NotFound("No reservations found.");
            }

            ViewBag.Before = _context.Entry(reservation).State;

            _context.Reservations.Attach(reservation);

            ViewBag.After = _context.Entry(reservation).State;

            // Detach again after the demonstration
            _context.Entry(reservation).State = EntityState.Detached;

            return View(reservation);
        }
    }
}
using System.ComponentModel.DataAnnotations;
using BeanSceneReservationSystem.Data;

namespace BeanSceneReservationSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Please enter a first name.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a last name.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a phone number.")]
        public string PhoneNumber { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        // Optional link to a registered Member account
        public string? UserId { get; set; }

        // Reservations belonging to this customer
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
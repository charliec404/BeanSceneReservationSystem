using System.ComponentModel.DataAnnotations;

namespace BeanSceneReservationSystem.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        
        [Required(ErrorMessage = "Please enter a first name.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a last name.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please enter a phone number.")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please select a sitting.")]
        public int SittingId { get; set; }
        public Sitting? Sitting { get; set; }
        public TimeOnly ReservationTime { get; set; }
        
        public int DurationMins { get; set; }

        public int NumOfGuests { get; set; }

        [Required(ErrorMessage = "Please select a reservation source.")]
        public string ReservationSource { get; set; } = string.Empty;

        public string? AdditionalNotes { get; set; }
        public string ReservationStatus { get; set; } = "Pending";
        public ICollection<ReservationTable> ReservationTables { get; set; } = new List<ReservationTable>();
    }
}
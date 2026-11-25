using System.ComponentModel.DataAnnotations;

namespace BeanSceneReservationSystem.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }

        [Required(ErrorMessage = "Please select a sitting.")]
        public int SittingId { get; set; }
        public virtual Sitting? Sitting { get; set; }
        public TimeOnly ReservationTime { get; set; }
        public int DurationMins { get; set; }
        public int NumOfGuests { get; set; }

        [Required(ErrorMessage = "Please select a reservation source.")]
        public string ReservationSource { get; set; } = string.Empty;

        public string? AdditionalNotes { get; set; }
        public string ReservationStatus { get; set; } = "Pending";
        public virtual ICollection<ReservationTable> ReservationTables { get; set; } = new List<ReservationTable>();
    }
}
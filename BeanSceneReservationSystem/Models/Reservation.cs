namespace BeanSceneReservationSystem.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int SittingId { get; set; }
        public Sitting? Sitting { get; set; }
        public TimeOnly ReservationTime { get; set; }
        public int DurationMins { get; set; }
        public int NumOfGuests { get; set; }
        public string ReservationSource { get; set; } = string.Empty;
        public string? AdditionalNotes { get; set; }
        public string ReservationStatus { get; set; } = "Pending";
        public ICollection<ReservationTable> ReservationTables { get; set; } = new List<ReservationTable>();
    }
}
namespace BeanSceneReservationSystem.ViewModels
{
    public class ReportsViewModel
    {
        // Date filters
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        // Reservation summary
        public int TotalReservations { get; set; }
        public int TotalGuests { get; set; }

        // Reservation status totals
        public int PendingReservations { get; set; }
        public int ConfirmedReservations { get; set; }
        public int CancelledReservations { get; set; }
        public int SeatedReservations { get; set; }
        public int CompletedReservations { get; set; }

        // Nested class for reservation status summaries
        public class ReservationStatusSummary
        {
            public string Status { get; set; } = string.Empty;
            public int Count { get; set; }
        }
    }
}
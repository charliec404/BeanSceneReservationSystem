namespace BeanSceneReservationSystem.Models
{
    public class ReservationTable
    {
        public int ReservationTableId { get; set; }
        public int ReservationId { get; set; }
        public virtual Reservation? Reservation { get; set; }
        public int TableId { get; set; }
        public virtual Table? Table { get; set; }
    }
}
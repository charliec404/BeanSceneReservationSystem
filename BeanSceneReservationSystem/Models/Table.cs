namespace BeanSceneReservationSystem.Models
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public int AreaId { get; set; }
        public virtual Area? Area { get; set; }
        public virtual ICollection<ReservationTable> ReservationTables { get; set; } = new List<ReservationTable>();
    }
}
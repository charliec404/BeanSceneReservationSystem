namespace BeanSceneReservationSystem.Models
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public int AreaId { get; set; }
        public Area? Area { get; set; }
        public ICollection<ReservationTable> ReservationTables { get; set; } = new List<ReservationTable>();
    }
}
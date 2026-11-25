namespace BeanSceneReservationSystem.Models
{
    public class Area
    {
        public int AreaId { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public virtual ICollection<Table> Tables { get; set; } = new List<Table>();
    }
}
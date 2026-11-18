namespace BeanSceneReservationSystem.Models
{
    public class Sitting
    {
        public int SittingId { get; set; }
        public string SittingType { get; set; } = string.Empty;
        public DateOnly SittingDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public bool isClosed { get; set; }
    }
}

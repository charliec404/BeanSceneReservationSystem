using System.ComponentModel.DataAnnotations;

namespace BeanSceneReservationSystem.Models
{
    public class Sitting
    {
        public int SittingId { get; set; }

        [Required(ErrorMessage = "Please select a sitting type.")]
        public string SittingType { get; set; } = string.Empty;

        public DateOnly SittingDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public bool isClosed { get; set; } = false;
    }
}
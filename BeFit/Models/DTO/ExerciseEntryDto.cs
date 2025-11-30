using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseEntryDto
    {
        [Display(Name = "Ciężar (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Series { get; set; }

        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        // ID wybierane z listy rozwijanej
        public int ExerciseTypeId { get; set; }
        public int TrainingSessionId { get; set; }
    }
}
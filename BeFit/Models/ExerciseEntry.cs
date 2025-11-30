using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseEntry
    {
        public int Id { get; set; }

        [Display(Name = "Ciężar (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Series { get; set; }

        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        [Display(Name = "Ćwiczenie")]
        public int ExerciseTypeId { get; set; }
        public virtual ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Sesja")]
        public int TrainingSessionId { get; set; }
        public virtual TrainingSession? TrainingSession { get; set; }
        public string UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa ćwiczenia")]
        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 50 znaków")]
        public string Name { get; set; }
        public virtual ICollection<ExerciseEntry>? ExerciseEntries { get; set; }
    }
}
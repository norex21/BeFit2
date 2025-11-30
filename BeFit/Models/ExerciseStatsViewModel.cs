using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseStatsViewModel
    {
        [Display(Name = "Nazwa ćwiczenia")]
        public string ExerciseName { get; set; }

        [Display(Name = "Liczba treningów (4 tyg)")]
        public int TimesPerformed { get; set; }

        [Display(Name = "Łączna liczba powtórzeń")]
        public int TotalReps { get; set; }

        [Display(Name = "Maksymalny ciężar")]
        public double MaxWeight { get; set; }

        [Display(Name = "Średni ciężar")]
        public double AvgWeight { get; set; }
    }
}
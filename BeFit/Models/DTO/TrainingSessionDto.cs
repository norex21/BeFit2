using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSessionDto
    {
        [Display(Name = "Początek treningu")]
        public DateTime StartDateTime { get; set; }

        [Display(Name = "Koniec treningu")]
        public DateTime EndDateTime { get; set; }
    }
}
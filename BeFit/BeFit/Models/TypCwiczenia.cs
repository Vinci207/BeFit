using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TypCwiczenia
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj nazwę ćwiczenia.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Nazwa musi mieć od 2 do 50 znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Nazwa { get; set; } = string.Empty;
    }
}
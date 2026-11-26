using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SesjaTreningowa : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data i godzina rozpoczęcia")]
        public DateTime DataRozpoczecia { get; set; }

        [Required]
        [Display(Name = "Data i godzina zakończenia")]
        public DateTime DataZakonczenia { get; set; }

        public string? UserId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DataZakonczenia <= DataRozpoczecia)
            {
                yield return new ValidationResult(
                    "Data zakończenia musi być późniejsza niż data rozpoczęcia.",
                    new[] { nameof(DataZakonczenia) });
            }

            if (DataRozpoczecia > DateTime.Now)
            {
                yield return new ValidationResult(
                    "Data rozpoczęcia nie może być w przyszłości.",
                    new[] { nameof(DataRozpoczecia) });
            }
        }
    }
}
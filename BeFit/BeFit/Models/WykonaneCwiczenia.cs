using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class WykonaneCwiczenie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Wybierz typ ćwiczenia.")]
        [Display(Name = "Typ ćwiczenia")]
        public int TypCwiczeniaId { get; set; }

        public TypCwiczenia? TypCwiczenia { get; set; }

        [Required(ErrorMessage = "Wybierz sesję treningową.")]
        [Display(Name = "Sesja treningowa")]
        public int SesjaTreningowaId { get; set; }

        public SesjaTreningowa? SesjaTreningowa { get; set; }

        [Range(0, 1000, ErrorMessage = "Obciążenie musi wynosić od 0 do 1000 kg.")]
        [Display(Name = "Obciążenie (kg, jeśli dotyczy)")]
        public decimal Obciazenie { get; set; }

        [Range(1, 50, ErrorMessage = "Liczba serii musi wynosić od 1 do 50.")]
        [Display(Name = "Liczba serii")]
        public int LiczbaSerii { get; set; }

        [Range(1, 500, ErrorMessage = "Liczba powtórzeń musi wynosić od 1 do 500.")]
        [Display(Name = "Liczba powtórzeń w serii")]
        public int LiczbaPowtorzen { get; set; }

        public string? UserId { get; set; }
    }
}

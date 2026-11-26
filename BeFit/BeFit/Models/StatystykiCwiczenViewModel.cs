
namespace BeFit.Models
{
    public class StatystykiCwiczenViewModel
    {
        public DateTime DataOd { get; set; }

        public DateTime DataDo { get; set; }

        public int LiczbaWykonan { get; set; }

        public int SumaPowtorzen { get; set; }

        public List<StatystykaTypuCwiczeniaViewModel> Wyniki { get; set; } = new();
    }

    public class StatystykaTypuCwiczeniaViewModel
    {
        public string NazwaCwiczenia { get; set; } = string.Empty;

        public int LiczbaWykonan { get; set; }

        public int SumaPowtorzen { get; set; }

        public decimal SrednieObciazenie { get; set; }

        public decimal MaksymalneObciazenie { get; set; }
    }
}

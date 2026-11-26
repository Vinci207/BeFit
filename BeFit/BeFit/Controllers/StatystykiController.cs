
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatystykiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StatystykiController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Wyświetlenie statystyk z ostatnich 4 tygodni
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var dataDo = DateTime.Now;
            var dataOd = dataDo.AddDays(-28);

            // Pobranie ćwiczeń należących do zalogowanego użytkownika
            var cwiczenia = await _context.WykonaneCwiczenia
                .Where(w =>
                    w.UserId == userId &&
                    w.SesjaTreningowa != null &&
                    w.SesjaTreningowa.DataRozpoczecia >= dataOd &&
                    w.SesjaTreningowa.DataRozpoczecia <= dataDo)
                .Select(w => new
                {
                    NazwaCwiczenia = w.TypCwiczenia!.Nazwa,
                    w.Obciazenie,
                    w.LiczbaSerii,
                    w.LiczbaPowtorzen
                })
                .ToListAsync();

            var statystyki = new StatystykiCwiczenViewModel
            {
                DataOd = dataOd,
                DataDo = dataDo,

                LiczbaWykonan = cwiczenia.Count,

                SumaPowtorzen = cwiczenia.Sum(
                    w => w.LiczbaSerii * w.LiczbaPowtorzen),

                Wyniki = cwiczenia
                    .GroupBy(w => w.NazwaCwiczenia)
                    .Select(g => new StatystykaTypuCwiczeniaViewModel
                    {
                        NazwaCwiczenia = g.Key,

                        LiczbaWykonan = g.Count(),

                        SumaPowtorzen = g.Sum(
                            w => w.LiczbaSerii * w.LiczbaPowtorzen),

                        SrednieObciazenie = g.Average(
                            w => w.Obciazenie),

                        MaksymalneObciazenie = g.Max(
                            w => w.Obciazenie)
                    })
                    .OrderBy(w => w.NazwaCwiczenia)
                    .ToList()
            };

            return View(statystyki);
        }
    }
}

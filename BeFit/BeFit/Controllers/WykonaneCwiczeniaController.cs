
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class WykonaneCwiczeniaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public WykonaneCwiczeniaController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Lista ćwiczeń z wybranej sesji treningowej
        public async Task<IActionResult> Index(int? sesjaId)
        {
            var userId = _userManager.GetUserId(User);

            if (sesjaId == null)
            {
                return BadRequest("Nie wybrano sesji treningowej.");
            }

            // Sprawdzamy, czy sesja należy do zalogowanego użytkownika
            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s =>
                    s.Id == sesjaId &&
                    s.UserId == userId);

            if (sesja == null)
            {
                return NotFound();
            }

            var cwiczenia = await _context.WykonaneCwiczenia
                .Include(w => w.TypCwiczenia)
                .Include(w => w.SesjaTreningowa)
                .Where(w =>
                    w.UserId == userId &&
                    w.SesjaTreningowaId == sesjaId)
                .ToListAsync();

            ViewBag.SesjaId = sesjaId;
            ViewBag.DataSesji = sesja.DataRozpoczecia;

            return View(cwiczenia);
        }

        // Formularz dodawania ćwiczenia
        public async Task<IActionResult> Create(int? sesjaId)
        {
            var userId = _userManager.GetUserId(User);

            var sesje = await _context.SesjeTreningowe
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.DataRozpoczecia)
                .ToListAsync();

            // Sprawdzenie, czy wybrana sesja należy do zalogowanego użytkownika
            if (sesjaId.HasValue && !sesje.Any(s => s.Id == sesjaId.Value))
            {
                return NotFound();
            }

            ViewBag.TypCwiczeniaId = new SelectList(
                await _context.TypyCwiczen.ToListAsync(),
                "Id",
                "Nazwa");

            ViewBag.SesjaTreningowaId = sesje.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.DataRozpoczecia.ToString("dd.MM.yyyy HH:mm"),
                Selected = sesjaId.HasValue && s.Id == sesjaId.Value
            }).ToList();

            return View();
        }

        // Zapis nowego wykonanego ćwiczenia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            WykonaneCwiczenie cwiczenie)
        {
            var userId = _userManager.GetUserId(User);

            // Sprawdzamy, czy wybrana sesja należy do użytkownika
            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s =>
                    s.Id == cwiczenie.SesjaTreningowaId &&
                    s.UserId == userId);

            // Sprawdzamy, czy wybrany typ ćwiczenia istnieje
            var typ = await _context.TypyCwiczen
                .FindAsync(cwiczenie.TypCwiczeniaId);

            if (sesja == null)
            {
                ModelState.AddModelError(
                    "SesjaTreningowaId",
                    "Wybierz swoją sesję treningową.");
            }

            if (typ == null)
            {
                ModelState.AddModelError(
                    "TypCwiczeniaId",
                    "Wybierz prawidłowy typ ćwiczenia.");
            }

            if (ModelState.IsValid)
            {
                // Użytkownik jest przypisywany automatycznie
                cwiczenie.UserId = userId;

                _context.WykonaneCwiczenia.Add(cwiczenie);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Index),
                    new { sesjaId = cwiczenie.SesjaTreningowaId });
            }

            var sesje = await _context.SesjeTreningowe
                .Where(s => s.UserId == userId)
                .ToListAsync();

            ViewBag.TypCwiczeniaId = new SelectList(
                await _context.TypyCwiczen.ToListAsync(),
                "Id",
                "Nazwa",
                cwiczenie.TypCwiczeniaId);

            ViewBag.SesjaTreningowaId = new SelectList(
                sesje,
                "Id",
                "DataRozpoczecia",
                cwiczenie.SesjaTreningowaId);

            return View(cwiczenie);
        }


        // Formularz edycji wykonanego ćwiczenia
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var cwiczenie = await _context.WykonaneCwiczenia
                .FirstOrDefaultAsync(w =>
                    w.Id == id &&
                    w.UserId == userId);

            if (cwiczenie == null)
            {
                return NotFound();
            }

            await PrzygotujListy(
                userId,
                cwiczenie.TypCwiczeniaId,
                cwiczenie.SesjaTreningowaId);

            return View(cwiczenie);
        }

        // Zapis zmian w wykonanym ćwiczeniu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,TypCwiczeniaId,SesjaTreningowaId,Obciazenie,LiczbaSerii,LiczbaPowtorzen")]
            WykonaneCwiczenie cwiczenie)
        {
            if (id != cwiczenie.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var zapisaneCwiczenie = await _context.WykonaneCwiczenia
                .FirstOrDefaultAsync(w =>
                    w.Id == id &&
                    w.UserId == userId);

            if (zapisaneCwiczenie == null)
            {
                return NotFound();
            }

            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s =>
                    s.Id == cwiczenie.SesjaTreningowaId &&
                    s.UserId == userId);

            var typIstnieje = await _context.TypyCwiczen
                .AnyAsync(t => t.Id == cwiczenie.TypCwiczeniaId);

            if (sesja == null)
            {
                ModelState.AddModelError(
                    "SesjaTreningowaId",
                    "Wybierz swoją sesję treningową.");
            }

            if (!typIstnieje)
            {
                ModelState.AddModelError(
                    "TypCwiczeniaId",
                    "Wybierz prawidłowy typ ćwiczenia.");
            }

            if (ModelState.IsValid)
            {
                zapisaneCwiczenie.TypCwiczeniaId = cwiczenie.TypCwiczeniaId;
                zapisaneCwiczenie.SesjaTreningowaId = cwiczenie.SesjaTreningowaId;
                zapisaneCwiczenie.Obciazenie = cwiczenie.Obciazenie;
                zapisaneCwiczenie.LiczbaSerii = cwiczenie.LiczbaSerii;
                zapisaneCwiczenie.LiczbaPowtorzen = cwiczenie.LiczbaPowtorzen;

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Index),
                    new { sesjaId = zapisaneCwiczenie.SesjaTreningowaId });
            }

            await PrzygotujListy(
                userId,
                cwiczenie.TypCwiczeniaId,
                cwiczenie.SesjaTreningowaId);

            return View(cwiczenie);
        }

        // Wyświetlenie szczegółów przed usunięciem ćwiczenia
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var cwiczenie = await _context.WykonaneCwiczenia
                .Include(w => w.TypCwiczenia)
                .Include(w => w.SesjaTreningowa)
                .FirstOrDefaultAsync(w =>
                    w.Id == id &&
                    w.UserId == userId);

            if (cwiczenie == null)
            {
                return NotFound();
            }

            return View(cwiczenie);
        }

        // Potwierdzenie usunięcia ćwiczenia
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var cwiczenie = await _context.WykonaneCwiczenia
                .FirstOrDefaultAsync(w =>
                    w.Id == id &&
                    w.UserId == userId);

            if (cwiczenie == null)
            {
                return NotFound();
            }

            var sesjaId = cwiczenie.SesjaTreningowaId;

            _context.WykonaneCwiczenia.Remove(cwiczenie);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Index),
                new { sesjaId = sesjaId });
        }

        // Przygotowanie list wyboru w formularzach
        private async Task PrzygotujListy(
            string? userId,
            int? wybranyTypId,
            int? wybranaSesjaId)
        {
            var typy = await _context.TypyCwiczen
                .OrderBy(t => t.Nazwa)
                .ToListAsync();

            ViewBag.TypCwiczeniaId = new SelectList(
                typy,
                "Id",
                "Nazwa",
                wybranyTypId);

            var sesje = await _context.SesjeTreningowe
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.DataRozpoczecia)
                .ToListAsync();

            ViewBag.SesjaTreningowaId = sesje.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.DataRozpoczecia.ToString("dd.MM.yyyy HH:mm"),
                Selected = wybranaSesjaId.HasValue &&
                           s.Id == wybranaSesjaId.Value
            }).ToList();
        }

    }

}
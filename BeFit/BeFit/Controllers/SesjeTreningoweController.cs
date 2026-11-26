using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class SesjeTreningoweController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public SesjeTreningoweController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Lista sesji zalogowanego użytkownika
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var sesje = await _context.SesjeTreningowe
                .Where(s => s.UserId == userId)
                .ToListAsync();

            return View(sesje);
        }

        // Szczegóły sesji
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (sesja == null)
                return NotFound();

            return View(sesja);
        }

        // Formularz dodawania sesji
        public IActionResult Create()
        {
            return View();
        }

        // Zapis nowej sesji
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SesjaTreningowa sesja)
        {
            if (ModelState.IsValid)
            {
                sesja.UserId = _userManager.GetUserId(User);

                _context.Add(sesja);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(sesja);
        }

        // Formularz edycji
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (sesja == null)
                return NotFound();

            return View(sesja);
        }

        // Zapis zmian
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SesjaTreningowa sesja)
        {
            if (id != sesja.Id)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            var sesjaWBazie = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (sesjaWBazie == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                sesjaWBazie.DataRozpoczecia = sesja.DataRozpoczecia;
                sesjaWBazie.DataZakonczenia = sesja.DataZakonczenia;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(sesja);
        }

        // Formularz usuwania
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (sesja == null)
                return NotFound();

            return View(sesja);
        }

        // Potwierdzenie usunięcia
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var sesja = await _context.SesjeTreningowe
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (sesja != null)
            {
                _context.SesjeTreningowe.Remove(sesja);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
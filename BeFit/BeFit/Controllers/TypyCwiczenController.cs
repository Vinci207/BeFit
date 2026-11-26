using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    public class TypyCwiczenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TypyCwiczenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lista ćwiczeń dostępna dla wszystkich
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var typy = await _context.TypyCwiczen.ToListAsync();

            return View(typy);
        }

        // Formularz dodawania ćwiczenia
        [Authorize(Roles = "Administrator")]
        public IActionResult Create()
        {
            return View();
        }

        // Zapis nowego ćwiczenia
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create(TypCwiczenia typCwiczenia)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typCwiczenia);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(typCwiczenia);
        }

        // Formularz edycji
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var typ = await _context.TypyCwiczen.FindAsync(id);

            if (typ == null)
                return NotFound();

            return View(typ);
        }

        // Zapis zmian
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int id, TypCwiczenia typCwiczenia)
        {
            if (id != typCwiczenia.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var typWBazie = await _context.TypyCwiczen.FindAsync(id);

                if (typWBazie == null)
                    return NotFound();

                typWBazie.Nazwa = typCwiczenia.Nazwa;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(typCwiczenia);
        }

        // Formularz usuwania
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var typ = await _context.TypyCwiczen
                .FirstOrDefaultAsync(t => t.Id == id);

            if (typ == null)
                return NotFound();

            return View(typ);
        }

        // Potwierdzenie usunięcia
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var typ = await _context.TypyCwiczen.FindAsync(id);

            if (typ != null)
            {
                _context.TypyCwiczen.Remove(typ);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
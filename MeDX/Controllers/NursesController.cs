using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalMiniProject.Data;
using HospitalMiniProject.Models;

namespace HospitalMiniProject.Controllers
{
    public class NursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Nurses
        public async Task<IActionResult> Index()
        {
            var nurses = await _context.Nurses.ToListAsync();
            return View(nurses);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Nurses nurse)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nurse);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nurse);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(long id)
        {
            var nurse = await _context.Nurses.FindAsync(id);

            if (nurse == null)
                return NotFound();

            return View(nurse);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Nurses nurse)
        {
            if (ModelState.IsValid)
            {
                _context.Update(nurse);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(nurse);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(long id)
        {
            var nurse = await _context.Nurses.FirstOrDefaultAsync(n => n.NurseId == id);

            if (nurse == null)
                return NotFound();

            return View(nurse);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var nurse = await _context.Nurses.FindAsync(id);

            if (nurse != null)
            {
                _context.Nurses.Remove(nurse);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        public async Task<IActionResult> Details(long id)
        {
            var nurse = await _context.Nurses.FirstOrDefaultAsync(n => n.NurseId == id);

            if (nurse == null)
                return NotFound();

            return View(nurse);
        }
    }
}
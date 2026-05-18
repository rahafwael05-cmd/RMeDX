using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalMiniProject.Data;
using HospitalMiniProject.Models;

namespace HospitalMiniProject.Controllers
{
    public class PatientNursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientNursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: List
        public async Task<IActionResult> Index()
        {
            var data = await _context.PatientNurses
                .Include(p => p.Nurse)
                .ToListAsync();

            return View(data);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientNurse model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(long id)
        {
            var item = await _context.PatientNurses.FindAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatientNurse model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(long id)
        {
            var item = await _context.PatientNurses
                .FirstOrDefaultAsync(x => x.PatientNurseId == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var item = await _context.PatientNurses.FindAsync(id);

            if (item != null)
            {
                _context.PatientNurses.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Details
        public async Task<IActionResult> Details(long id)
        {
            var item = await _context.PatientNurses
                .Include(p => p.Nurse)
                .FirstOrDefaultAsync(x => x.PatientNurseId == id);

            if (item == null)
                return NotFound();

            return View(item);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalMiniProject.Data;
using HospitalMiniProject.Models;

namespace HospitalMiniProject.Controllers
{
    public class VitalReadingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VitalReadingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: List
        public async Task<IActionResult> Index()
        {
            var data = await _context.VitalReadings
                .Include(v => v.Nurse)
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
        public async Task<IActionResult> Create(VitalReading model)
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
            var item = await _context.VitalReadings.FindAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VitalReading model)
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
            var item = await _context.VitalReadings
                .FirstOrDefaultAsync(x => x.VitalReadingId == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var item = await _context.VitalReadings.FindAsync(id);

            if (item != null)
            {
                _context.VitalReadings.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Details
        public async Task<IActionResult> Details(long id)
        {
            var item = await _context.VitalReadings
                .Include(v => v.Nurse)
                .FirstOrDefaultAsync(x => x.VitalReadingId == id);

            if (item == null)
                return NotFound();

            return View(item);
        }
    }
}
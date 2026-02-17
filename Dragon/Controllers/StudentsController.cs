using Dragon.Data;
using Dragon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CollegeProject.Controllers
{
    public class StudentsController : Controller
    {
        private readonly CollegeDbContext _context;

        public StudentsController(CollegeDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = _context.Students
                .Include(s => s.CourseStream)
                .Include(s => s.Parent);

            return View(await students.ToListAsync());
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewData["CourseStreamId"] = new SelectList(_context.CourseStreams, "Id", "Name");
            ViewData["ParentId"] = new SelectList(_context.Parents, "Id", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            // DEBUG: confirm POST is hit
            Console.WriteLine("POST Create Student HIT");

            // Always try to save (we already validated UI)
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            ViewData["CourseStreamId"] = new SelectList(_context.CourseStreams, "Id", "Name", student.CourseStreamId);
            ViewData["ParentId"] = new SelectList(_context.Parents, "Id", "Name", student.ParentId);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            _context.Update(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.CourseStream)
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
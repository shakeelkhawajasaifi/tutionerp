using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class PdfnotesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public PdfnotesController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // 1. LIST & FORM VIEW
        [HttpGet]
        public async Task<IActionResult> Pdfnotes(int? courseId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadCourses(tid.Value);

            // Yahan PdfNotess DbSet use kiya gaya hai
            var query = _db.PdfNotess.Include(x => x.CreateCourses)
                .Where(x => x.TuitionId == tid.Value && x.Active == 1);

            if (courseId.HasValue && courseId > 0)
            {
                query = query.Where(x => x.CourseId == courseId.Value);
                ViewBag.SelectedCourseName = await _db.CreateCoursess
                    .Where(c => c.CourseId == courseId).Select(c => c.CourseName).FirstOrDefaultAsync();
            }

            var notes = await query.OrderByDescending(x => x.CreatedDate).ToListAsync();
            ViewBag.SelectedCourseId = courseId;

            return View(notes);
        }

        // 2. CREATE (Upload PDF)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PdfNotes model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            if (model.CourseId <= 0)
                ModelState.AddModelError("CourseId", "Please select a course.");

            if (model.PdfFile == null || model.PdfFile.Length == 0)
                ModelState.AddModelError("PdfFile", "Please select a PDF file.");

            if (ModelState.IsValid)
            {
                
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Pdfnotes");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.PdfFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.PdfFile.CopyToAsync(fileStream);
                }

                // 3. डेटाबेस में सेव करें
                model.FilePath = "/Pdfnotes/" + uniqueFileName;
                model.TuitionId = tid.Value;
                model.Active = 1;
                model.CreatedDate = DateTime.UtcNow;

                // Yahan bhi PdfNotess DbSet use kiya gaya hai
                _db.PdfNotess.Add(model);
                await _db.SaveChangesAsync();

                TempData["Success"] = "PDF Note uploaded successfully!";
                return RedirectToAction("Pdfnotes", new { courseId = model.CourseId });
            }

            TempData["Error"] = "Please check the form and try again.";
            return RedirectToAction("Pdfnotes", new { courseId = model.CourseId });
        }

        // 3. DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id, int courseId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            // Yahan bhi PdfNotess DbSet use kiya gaya hai
            var pdf = await _db.PdfNotess.FirstOrDefaultAsync(x => x.PdfNoteId == id && x.TuitionId == tid);
            if (pdf != null)
            {
                pdf.Active = 0; // Soft delete
                await _db.SaveChangesAsync();
                TempData["Success"] = "PDF Note deleted successfully!";
            }
            return RedirectToAction("Pdfnotes", new { courseId = courseId });
        }

        private async Task LoadCourses(int tid)
        {
            ViewBag.CourseList = new SelectList(
                await _db.CreateCoursess.Where(c => c.TuitionId == tid && c.Active == 1).OrderBy(c => c.CourseName).ToListAsync(),
                "CourseId", "CourseName"
            );
        }
    }
}
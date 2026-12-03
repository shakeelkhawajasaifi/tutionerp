using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CoursecreateController : Controller
    {
        private readonly AppDbContext _db;
        public CoursecreateController(AppDbContext db) { _db = db; }

        // LIST
        [HttpGet]
        public async Task<IActionResult> Coursecreate()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            CreateCourses modell= new CreateCourses();
            modell.Coursecode = GenerateRandomSubjectCode();

            await LoadData(tid.Value);
            return View(modell);
        }

        private string GenerateRandomSubjectCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            Random random = new Random();
            string result = "";

            for (int i = 0; i < 8; i++)
            {
                result += chars[random.Next(chars.Length)];
            }

            return result;
        }
        // CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Coursecreate(CreateCourses model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            model.CourseName = (model.CourseName ?? "").Trim();
            model.Coursecode = (model.Coursecode ?? "").Trim().ToUpper();

            await ValidateCourse(model, tid.Value, 0);

            if (!ModelState.IsValid)
            {
                await LoadData(tid.Value);
                return View(model);
            }

            model.CourseId = 0;
            model.Active = 1;
            model.CreatedDate = DateTime.UtcNow;
            _db.CreateCoursess.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Course created successfully!";
            return RedirectToAction(nameof(Coursecreate));
        }

        // EDIT: GET DATA
        [HttpGet]
        public async Task<IActionResult> GetCourse(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var c = await _db.CreateCoursess.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CourseId == id && x.TuitionId == tid && x.Active == 1);
            if (c == null) return NotFound();

            return Json(new { courseId = c.CourseId, courseName = c.CourseName, coursecode = c.Coursecode });
        }

        // UPDATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCourse(CreateCourses model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            var existing = await _db.CreateCoursess
                .FirstOrDefaultAsync(x => x.CourseId == model.CourseId && x.TuitionId == tid && x.Active == 1);
            if (existing == null) return NotFound();

            model.CourseName = (model.CourseName ?? "").Trim();
            model.Coursecode = (model.Coursecode ?? "").Trim().ToUpper();

            await ValidateCourse(model, tid.Value, model.CourseId);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(Coursecreate));
            }

            existing.CourseName = model.CourseName;
            existing.Coursecode = model.Coursecode;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Course updated successfully!";
            return RedirectToAction(nameof(Coursecreate));
        }

        // DELETE (soft)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var c = await _db.CreateCoursess.FirstOrDefaultAsync(x => x.CourseId == id && x.TuitionId == tid);
            if (c != null)
            {
                c.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Course deleted successfully!";
            }
            return RedirectToAction(nameof(Coursecreate));
        }

        // HELPERS
        private async Task ValidateCourse(CreateCourses model, int tid, int selfId)
        {
            if (string.IsNullOrWhiteSpace(model.CourseName))
                ModelState.AddModelError("CourseName", "Please enter course name.");

            if (string.IsNullOrWhiteSpace(model.Coursecode))
                ModelState.AddModelError("Coursecode", "Please enter course code.");

            if (!string.IsNullOrWhiteSpace(model.Coursecode))
            {
                bool dup = await _db.CreateCoursess.AnyAsync(x =>
                    x.TuitionId == tid && x.Active == 1 && x.CourseId != selfId &&
                    x.Coursecode == model.Coursecode);
                if (dup)
                    ModelState.AddModelError("Coursecode", "This course code already exists.");
            }
        }

        private async Task LoadData(int tid)
        {
            ViewBag.CourseList = await _db.CreateCoursess.AsNoTracking()
                .Where(c => c.TuitionId == tid && c.Active == 1)
                .OrderBy(c => c.CourseName)
                .ToListAsync();
        }
    }
}
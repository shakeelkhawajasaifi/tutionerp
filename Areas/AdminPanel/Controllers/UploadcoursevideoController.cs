using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class UploadcoursevideoController : Controller
    {
        private readonly AppDbContext _db;

        public UploadcoursevideoController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Uploadcoursevideo(int? courseId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadCourses(tid.Value);

            var query = _db.UploadCoursevideoss.Include(x => x.CreateCourses)
                .Where(x => x.TuitionId == tid.Value && x.Active == 1);

            if (courseId.HasValue && courseId > 0)
            {
                query = query.Where(x => x.courseId == courseId.Value);
                ViewBag.SelectedCourseName = await _db.CreateCoursess
                    .Where(c => c.CourseId == courseId)
                    .Select(c => c.CourseName)
                    .FirstOrDefaultAsync();
            }

            var videos = await query.OrderBy(x => x.DisplayOrder).ToListAsync();
            ViewBag.SelectedCourseId = courseId;

            return View(videos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UploadCoursevideos model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            if (model.courseId <= 0)
            {
                ModelState.AddModelError("courseId", "Please select a course.");
            }

            if (ModelState.IsValid)
            {
                model.TuitionId = tid.Value;
                model.courseVideoId = 0;
                model.Active = 1;
                model.CreatedDate = DateTime.UtcNow;

                _db.UploadCoursevideoss.Add(model);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Video link added successfully!";
                return RedirectToAction("Uploadcoursevideo", new { courseId = model.courseId });
            }

            TempData["Error"] = "Please fill all required fields.";
            return RedirectToAction("Uploadcoursevideo", new { courseId = model.courseId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int courseId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var video = await _db.UploadCoursevideoss
                .FirstOrDefaultAsync(x => x.courseVideoId == id && x.TuitionId == tid);

            if (video != null)
            {
                video.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Video removed successfully!";
            }
            return RedirectToAction("Uploadcoursevideo", new { courseId = courseId });
        }

        private async Task LoadCourses(int tid)
        {
            ViewBag.CourseList = new SelectList(
                await _db.CreateCoursess
                    .Where(c => c.TuitionId == tid && c.Active == 1)
                    .OrderBy(c => c.CourseName)
                    .ToListAsync(),
                "CourseId", "CourseName"
            );
        }
    }
}
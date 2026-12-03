using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Student = ErpsoftwareTution.Areas.AdminPanel.Models.StudentRegistration;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class StudentRegistrationController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public StudentRegistrationController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> StudentRegistration()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await Loaddata(tid.Value); 
            await LoadList(tid.Value);
            return View(new Student());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(Student model, IFormFile? profileImage)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            if (model.DateOfBirth == default)
                ModelState.AddModelError("DateOfBirth", "Date of Birth is required");

            if (await _db.StudentRegistrations.AnyAsync(x => x.IsActive && x.Email == model.Email))
                ModelState.AddModelError("Email", "This email already exists.");

            if (!ModelState.IsValid)
            {
                await Loaddata(tid.Value); 
                await LoadList(tid.Value);
                return View("StudentRegistration", model);
            }

            model.StudentId = 0;
            model.IsActive = true;
            model.RegistrationDate = DateTime.UtcNow;
            model.Password = BCrypt.Net.BCrypt.HashPassword(model.Password);
            model.ProfileImagePath = await SaveImage(profileImage);

            _db.StudentRegistrations.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Student registered successfully!";
            return RedirectToAction(nameof(StudentRegistration));
        }

        [HttpGet]
        public async Task<IActionResult> GetStudent(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var s = await _db.StudentRegistrations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.StudentId == id && x.TuitionId == tid && x.IsActive);

            if (s == null) return NotFound();

            return Json(new
            {
                s.StudentId,
                s.FullName,
                DateOfBirth = s.DateOfBirth.ToString("yyyy-MM-dd"),
                s.Gender,
                s.classmasterid, 
                s.Board,
                s.SchoolName,
                s.ParentName,
                s.ParentPhone,
                s.StudentPhone,
                s.Address,
                s.Email
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStudent(Student model, IFormFile? profileImage)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");
            if (string.IsNullOrWhiteSpace(model.Password)) ModelState.Remove("Password");

            var existing = await _db.StudentRegistrations
                .FirstOrDefaultAsync(x => x.StudentId == model.StudentId && x.TuitionId == tid && x.IsActive);
            if (existing == null) return NotFound();

            if (model.DateOfBirth == default)
                ModelState.AddModelError("DateOfBirth", "Date of Birth is required");

            if (await _db.StudentRegistrations.AnyAsync(x => x.IsActive && x.StudentId != model.StudentId && x.Email == model.Email))
                ModelState.AddModelError("Email", "This email already exists.");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(StudentRegistration));
            }

            model.TuitionId = existing.TuitionId;
            model.RegistrationDate = existing.RegistrationDate;
            model.IsActive = existing.IsActive;
            model.ProfileImagePath = existing.ProfileImagePath;
            model.Password = string.IsNullOrWhiteSpace(model.Password)
                ? existing.Password
                : BCrypt.Net.BCrypt.HashPassword(model.Password);

            var newImage = await SaveImage(profileImage);
            if (newImage != null) model.ProfileImagePath = newImage;

            _db.Entry(existing).CurrentValues.SetValues(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Student updated successfully!";
            return RedirectToAction(nameof(StudentRegistration));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var s = await _db.StudentRegistrations
                .FirstOrDefaultAsync(x => x.StudentId == id && x.TuitionId == tid);

            if (s != null)
            {
                s.IsActive = false;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Student deleted successfully!";
            }
            return RedirectToAction(nameof(StudentRegistration));
        }

        private async Task LoadList(int tid)
        {
            ViewBag.StudentList = await _db.StudentRegistrations
                .Include(x => x.ClassMaster) 
                .AsNoTracking()
                .Where(x => x.TuitionId == tid && x.IsActive)
                .OrderByDescending(x => x.StudentId)
                .ToListAsync();
        }

      
        private async Task Loaddata(int tid)
        {
            ViewBag.Classes = await _db.ClassMasters
               .AsNoTracking()
               .Where(c => c.TuitionId == tid && c.Active == 1)
               .OrderBy(c => c.classorder).ThenBy(c => c.classname)
               .Select(c => new SelectListItem { Value = c.classmasterid.ToString(), Text = c.classname })
               .ToListAsync();
        }

        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext) || file.Length > 2 * 1024 * 1024) return null;

            var folder = Path.Combine(_env.WebRootPath, "uploads", "students");
            Directory.CreateDirectory(folder);

            var name = Guid.NewGuid().ToString("N") + ext;
            using (var fs = new FileStream(Path.Combine(folder, name), FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            return "/uploads/students/" + name;
        }
    }
}
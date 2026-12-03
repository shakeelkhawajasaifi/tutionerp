using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public TeacherController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ---------------------------------------------------------
        // LIST + ADD FORM
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> TeacherRegistration()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadList(tid.Value);

            var model = new Teachermaster
            {
                EmployeeCode = await NextEmployeeCode(tid.Value),
                JoiningDate = DateTime.Today
            };
            return View(model);
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeacher(Teachermaster model, IFormFile? ProfileImageFile)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            if (await _db.Teachermasters.AnyAsync(x => x.TuitionId == tid && x.Active == 1 && x.EmployeeCode == model.EmployeeCode))
                ModelState.AddModelError("EmployeeCode", "This employee code already exists.");

            if (await _db.Teachermasters.AnyAsync(x => x.TuitionId == tid && x.Active == 1 && x.MobileNumber == model.MobileNumber))
                ModelState.AddModelError("MobileNumber", "A teacher with this mobile number already exists.");

            if (!ModelState.IsValid)
            {
                await LoadList(tid.Value);
                return View("TeacherRegistration", model);
            }

            model.TeacherId = 0;
            model.Active = 1;
            model.CreatedAt = DateTime.UtcNow;
            model.ProfileImage = await SaveImage(ProfileImageFile);

            _db.Teachermasters.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Teacher added successfully!";
            return RedirectToAction(nameof(TeacherRegistration));
        }

        // ---------------------------------------------------------
        // STATES of a country (JSON, state dropdown isse bharta hai)
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetStates(int countryId)
        {
            if (HttpContext.Session.GetInt32("TutionId") == null) return Unauthorized();

            // NOTE: StateMaster ke property names (StateId / StateName / CountryId) check karo
            var states = await _db.StateMasters
                .AsNoTracking()
                .Where(s => s.CountryId == countryId)
                .OrderBy(s => s.StateName)
                .Select(s => new { id = s.StateId, name = s.StateName })
                .ToListAsync();

            return Json(states);
        }

        // ---------------------------------------------------------
        // EDIT POPUP DATA (JSON, form isse bharta hai)
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetTeacher(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var t = await _db.Teachermasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TeacherId == id && x.TuitionId == tid && x.Active == 1);

            if (t == null) return NotFound();

            return Json(new
            {
                t.TeacherId,
                t.Title,
                t.FirstName,
                t.LastName,
                t.FatherOrSpouseName,
                t.Gender,
                DateOfBirth = t.DateOfBirth?.ToString("yyyy-MM-dd"),
                t.NameOnIdCard,
                t.ProfileImage,
                t.EmployeeCode,
                t.EmployeeType,
                t.Department,
                t.Designation,
                JoiningDate = t.JoiningDate?.ToString("yyyy-MM-dd"),
                Salary = t.Salary.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                t.RfidCardNo,
                t.MobileNumber,
                t.AlternateNumber,
                t.Email,
                t.AddressLine1,
                t.AddressLine2,
                t.PostalCode,
                t.CountryId,
                t.StateId,
                t.CityName,
                t.NationalOrTaxId,
                t.BankName,
                t.AccountNo,
                t.BankHolderName,
                t.IfscOrSwiftCode,
                t.IbanNumber,
                t.NomineeName,
                t.NomineeRelation,
                t.Username,
                t.Remarks
                // Password jaan-bujhkar nahi bheja
            });
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTeacher(Teachermaster model, IFormFile? ProfileImageFile)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            var existing = await _db.Teachermasters
                .FirstOrDefaultAsync(t => t.TeacherId == model.TeacherId && t.TuitionId == tid && t.Active == 1);
            if (existing == null) return NotFound();

            if (await _db.Teachermasters.AnyAsync(x => x.TuitionId == tid && x.Active == 1 && x.TeacherId != model.TeacherId && x.EmployeeCode == model.EmployeeCode))
                ModelState.AddModelError("EmployeeCode", "This employee code already exists.");

            if (await _db.Teachermasters.AnyAsync(x => x.TuitionId == tid && x.Active == 1 && x.TeacherId != model.TeacherId && x.MobileNumber == model.MobileNumber))
                ModelState.AddModelError("MobileNumber", "A teacher with this mobile number already exists.");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(TeacherRegistration));
            }

            // Jo fields form se nahi aati, unhe preserve karo
            model.TuitionId = existing.TuitionId;
            model.Active = existing.Active;
            model.CreatedAt = existing.CreatedAt;
            model.LastLoginDate = existing.LastLoginDate;
            model.ProfileImage = existing.ProfileImage;
            if (string.IsNullOrWhiteSpace(model.Password)) model.Password = existing.Password;

            var newImage = await SaveImage(ProfileImageFile);
            if (newImage != null) model.ProfileImage = newImage;

            _db.Entry(existing).CurrentValues.SetValues(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Teacher updated successfully!";
            return RedirectToAction(nameof(TeacherRegistration));
        }

        // ---------------------------------------------------------
        // SOFT DELETE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var teacher = await _db.Teachermasters
                .FirstOrDefaultAsync(t => t.TeacherId == id && t.TuitionId == tid);

            if (teacher != null)
            {
                teacher.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Teacher deleted successfully!";
            }
            return RedirectToAction(nameof(TeacherRegistration));
        }

        // ---------------------------------------------------------
        // HELPERS
        // ---------------------------------------------------------
        private async Task LoadList(int tid)
        {
            ViewBag.TeacherList = await _db.Teachermasters
                .AsNoTracking()
                .Where(t => t.TuitionId == tid && t.Active == 1)
                .OrderByDescending(t => t.TeacherId)
                .ToListAsync();

            // Country dropdown
            // NOTE: property names (CountryId / CountryName) apni CountryMaster class ke hisaab se check karo
            ViewBag.Countries = await _db.CountryMasters
                .AsNoTracking()
                .OrderBy(c => c.CountryName)
                .Select(c => new SelectListItem { Value = c.CountryId.ToString(), Text = c.CountryName })
                .ToListAsync();
        }

        private async Task<string> NextEmployeeCode(int tid)
        {
            int count = await _db.Teachermasters.CountAsync(t => t.TuitionId == tid);
            string code;
            do
            {
                count++;
                code = "TCH" + count.ToString("D3");
            }
            while (await _db.Teachermasters.AnyAsync(t => t.TuitionId == tid && t.EmployeeCode == code));
            return code;
        }

        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext) || file.Length > 2 * 1024 * 1024) return null;

            var folder = Path.Combine(_env.WebRootPath, "uploads", "teachers");
            Directory.CreateDirectory(folder);

            var name = Guid.NewGuid().ToString("N") + ext;
            using (var fs = new FileStream(Path.Combine(folder, name), FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            return "/uploads/teachers/" + name;
        }
    }
}
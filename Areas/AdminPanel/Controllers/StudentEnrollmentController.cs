using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class StudentEnrollmentController : Controller
    {
        private readonly AppDbContext _db;
        public StudentEnrollmentController(AppDbContext db) { _db = db; }

        // 1. LIST + FORM
        [HttpGet]
        public async Task<IActionResult> Enroll()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadDropdowns(tid.Value);

            // सिर्फ Active (जो डिलीट नहीं हुए हैं) एनरोलमेंट्स दिखाएं
            var enrollments = await _db.StudentEnrollments
                .Include(e => e.Student)
                .Include(e => e.Batch)
                .Where(e => e.TuitionId == tid && e.Active == 1) // 🔥 Active == 1
                .OrderByDescending(e => e.EnrollmentId)
                .ToListAsync();

            return View(enrollments);
        }

        // 2. CREATE (Enroll Student)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(StudentEnrollment model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");
            ModelState.Remove("Student");
            ModelState.Remove("Batch");
            ModelState.Remove("Tuition");
            bool alreadyEnrolled = await _db.StudentEnrollments.AnyAsync(e =>
                e.StudentId == model.StudentId && e.BatchId == model.BatchId && e.Active == 1);

            if (alreadyEnrolled)
            {
                TempData["Error"] = "This student is already enrolled in the selected batch.";
                return RedirectToAction(nameof(Enroll));
            }

            if (ModelState.IsValid)
            {
                model.TuitionId = tid.Value;
                model.EnrollmentDate = DateTime.UtcNow;
                model.Status = "Active";
                model.Active = 1; // 🔥 नया रिकॉर्ड एक्टिव होगा

                _db.StudentEnrollments.Add(model);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Student enrolled successfully!";
            }
            else
            {
                TempData["Error"] = "Please select both student and batch.";
            }

            return RedirectToAction(nameof(Enroll));
        }

        // 3. EDIT (GET DATA)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var enrollment = await _db.StudentEnrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == id && e.TuitionId == tid && e.Active == 1);

            if (enrollment == null) return NotFound();

            await LoadDropdowns(tid.Value);

            // हम एडिट पेज पर वही फॉर्म दिखाएंगे, लेकिन डेटा पहले से भरा होगा
            return View("Enroll", await _db.StudentEnrollments
                .Include(e => e.Student).Include(e => e.Batch)
                .Where(e => e.TuitionId == tid && e.Active == 1)
                .ToListAsync());

            // नोट: अगर आपको सिर्फ मॉडल भेजना है तो नीचे वाला कोड इस्तेमाल करें
            // return View("Enroll", new List<StudentEnrollment> { enrollment });
        }

        // 4. EDIT (POST DATA)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentEnrollment model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var existing = await _db.StudentEnrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == model.EnrollmentId && e.TuitionId == tid);

            if (existing == null) return NotFound();

            if (ModelState.IsValid)
            {
                existing.StudentId = model.StudentId;
                existing.BatchId = model.BatchId;
                existing.TotalFees = model.TotalFees; // फीस अपडेट होगी
                existing.Status = model.Status;

                await _db.SaveChangesAsync();
                TempData["Success"] = "Enrollment updated successfully!";
            }
            else
            {
                TempData["Error"] = "Please fill the required fields.";
            }

            return RedirectToAction(nameof(Enroll));
        }

        // 5. SOFT DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var enrollment = await _db.StudentEnrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == id && e.TuitionId == tid);

            if (enrollment != null)
            {
                enrollment.Active = 0; // 🔥 सॉफ्ट डिलीट (डेटा डिलीट नहीं होगा, बस हाइड हो जाएगा)
                await _db.SaveChangesAsync();
                TempData["Success"] = "Enrollment removed successfully!";
            }
            return RedirectToAction(nameof(Enroll));
        }

        // HELPER: Dropdowns
        private async Task LoadDropdowns(int tid)
        {
            ViewBag.Students = new SelectList(await _db.StudentRegistrations
                .Where(s => s.TuitionId == tid && s.IsActive)
                .OrderBy(s => s.FullName).ToListAsync(), "StudentId", "FullName");

            ViewBag.Batches = new SelectList(await _db.BatchMasters
                .Where(b => b.TuitionId == tid && b.Active == 1)
                .OrderBy(b => b.BatchName).ToListAsync(), "Batchid", "BatchName");
        }
    }
}
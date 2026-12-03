using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class SubjectTeacherMappingController : Controller
    {
        private readonly AppDbContext _db;

        public SubjectTeacherMappingController(AppDbContext db)
        {
            _db = db;
        }

        // ---------------------------------------------------------
        // LIST & LOAD DROPDOWNS
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> SubjectTeacherMapping()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadData(tid.Value);
            return View(new Subjectterachermapping());
        }

        // ---------------------------------------------------------
        // AJAX: GET BATCHES BY CLASS
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetBatches(int classId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Json(new List<object>());

            var batches = await _db.BatchMasters
                .AsNoTracking()
                .Where(b => b.classmasterid == classId && b.TuitionId == tid.Value && b.Active == 1)
                .OrderBy(b => b.BatchName)
                .Select(b => new { value = b.Batchid, text = b.BatchName })
                .ToListAsync();

            return Json(batches);
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMapping(Subjectterachermapping model, int TempClassId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            await ValidateMapping(model, tid.Value, 0);

            if (!ModelState.IsValid)
            {
                await LoadData(tid.Value);
                ViewBag.SelectedClassId = TempClassId; // to keep class selected on error
                return View("SubjectTeacherMapping", model);
            }

            model.MappingId = 0;
            model.Active = 1;
            _db.Subjectterachermappings.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Subject mapped to teacher successfully!";
            return RedirectToAction(nameof(SubjectTeacherMapping));
        }

        // ---------------------------------------------------------
        // EDIT: GET DATA
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetMapping(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var mapping = await _db.Subjectterachermappings
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MappingId == id && m.TuitionId == tid && m.Active == 1);

            if (mapping == null) return NotFound();

            var batch = await _db.BatchMasters.FirstOrDefaultAsync(b => b.Batchid == mapping.Batchid);
            int classId = batch?.classmasterid ?? 0;

            return Json(new
            {
                mapping.MappingId,
                ClassId = classId,
                mapping.Batchid,
                mapping.subjectId,
                mapping.TeacherId
            });
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateMapping(Subjectterachermapping model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            var existing = await _db.Subjectterachermappings
                .FirstOrDefaultAsync(m => m.MappingId == model.MappingId && m.TuitionId == tid && m.Active == 1);

            if (existing == null) return NotFound();

            await ValidateMapping(model, tid.Value, model.MappingId);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(SubjectTeacherMapping));
            }

            existing.Batchid = model.Batchid;
            existing.subjectId = model.subjectId;
            existing.TeacherId = model.TeacherId;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Mapping updated successfully!";
            return RedirectToAction(nameof(SubjectTeacherMapping));
        }

        // ---------------------------------------------------------
        // DELETE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var mapping = await _db.Subjectterachermappings
                .FirstOrDefaultAsync(m => m.MappingId == id && m.TuitionId == tid);

            if (mapping != null)
            {
                mapping.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Mapping deleted successfully!";
            }
            return RedirectToAction(nameof(SubjectTeacherMapping));
        }

        // ---------------------------------------------------------
        // HELPERS
        // ---------------------------------------------------------
        private async Task ValidateMapping(Subjectterachermapping model, int tid, int selfId)
        {
            if (!model.Batchid.HasValue || model.Batchid <= 0)
                ModelState.AddModelError("Batchid", "Please select a batch.");

            if (!model.subjectId.HasValue || model.subjectId <= 0)
                ModelState.AddModelError("subjectId", "Please select a subject.");

            if (!model.TeacherId.HasValue || model.TeacherId <= 0)
                ModelState.AddModelError("TeacherId", "Please select a teacher.");

            if (model.Batchid.HasValue && model.subjectId.HasValue)
            {
                bool dup = await _db.Subjectterachermappings.AnyAsync(m =>
                    m.TuitionId == tid && m.Active == 1 && m.MappingId != selfId &&
                    m.Batchid == model.Batchid && m.subjectId == model.subjectId);

                if (dup)
                    ModelState.AddModelError("subjectId", "This subject is already mapped to a teacher in the selected batch.");
            }
        }

        private async Task LoadData(int tid)
        {
            // List Query Fixed - using FirstName + LastName
            var rows = await (
                from m in _db.Subjectterachermappings.AsNoTracking()
                where m.TuitionId == tid && m.Active == 1
                join b in _db.BatchMasters.AsNoTracking() on m.Batchid equals b.Batchid into bj
                from b in bj.DefaultIfEmpty()
                join c in _db.ClassMasters.AsNoTracking() on b.classmasterid equals c.classmasterid into cj
                from c in cj.DefaultIfEmpty()
                join s in _db.Subjectmasters.AsNoTracking() on m.subjectId equals s.subjectId into sj
                from s in sj.DefaultIfEmpty()
                join t in _db.Teachermasters.AsNoTracking() on m.TeacherId equals t.TeacherId into tj
                from t in tj.DefaultIfEmpty()
                orderby m.MappingId descending
                select new MappingRow
                {
                    MappingId = m.MappingId,
                    ClassName = c != null ? c.classname : "",
                    BatchName = b != null ? b.BatchName : "",
                    SubjectName = s != null ? s.subjectName : "",
                    TeacherName = t != null ? t.FirstName + " " + t.LastName : ""
                }
            ).ToListAsync();

            ViewBag.MappingList = rows;

            ViewBag.Classes = await _db.ClassMasters.AsNoTracking()
                .Where(c => c.TuitionId == tid && c.Active == 1)
                .Select(c => new SelectListItem { Value = c.classmasterid.ToString(), Text = c.classname })
                .ToListAsync();

            ViewBag.Subjects = await _db.Subjectmasters.AsNoTracking()
                .Where(s => s.TuitionId == tid && s.Active == 1)
                .Select(s => new SelectListItem { Value = s.subjectId.ToString(), Text = s.subjectName })
                .ToListAsync();

            ViewBag.Teachers = await _db.Teachermasters.AsNoTracking()
                .Where(t => t.TuitionId == tid && t.Active == 1)
                .Select(t => new SelectListItem
                {
                    Value = t.TeacherId.ToString(),
                    Text = t.FirstName + " " + (t.LastName ?? "")
                })
                .ToListAsync();
        }
    }

    public class MappingRow
    {
        public int MappingId { get; set; }
        public string? ClassName { get; set; }
        public string? BatchName { get; set; }
        public string? SubjectName { get; set; }
        public string? TeacherName { get; set; }
    }
}
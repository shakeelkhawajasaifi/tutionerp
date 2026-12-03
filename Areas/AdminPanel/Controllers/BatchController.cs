using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class BatchController : Controller
    {
        private readonly AppDbContext _db;

        public BatchController(AppDbContext db)
        {
            _db = db;
        }

        // ---------------------------------------------------------
        // LIST + ADD/EDIT POPUP PAGE
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Batchcreate()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadData(tid.Value);
            return View(new BatchMaster());
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBatch(BatchMaster model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");
            ModelState.Remove("ClassMaster");

            await Validate(model, tid.Value, 0);

            if (!ModelState.IsValid)
            {
                await LoadData(tid.Value);
                return View("Batchcreate", model);
            }

            model.Batchid = 0;
            model.Active = 1;
            model.BatchName = model.BatchName!.Trim();
            _db.BatchMasters.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Batch added successfully!";
            return RedirectToAction(nameof(Batchcreate));
        }

        // ---------------------------------------------------------
        // EDIT POPUP DATA (JSON, form isse bharta hai)
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetBatch(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var b = await _db.BatchMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Batchid == id && x.TuitionId == tid && x.Active == 1);

            if (b == null) return NotFound();

            return Json(new { b.Batchid, b.BatchName, b.TeacherId, b.classmasterid });
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBatch(BatchMaster model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");
            ModelState.Remove("ClassMaster");

            var existing = await _db.BatchMasters
                .FirstOrDefaultAsync(x => x.Batchid == model.Batchid && x.TuitionId == tid && x.Active == 1);
            if (existing == null) return NotFound();

            await Validate(model, tid.Value, model.Batchid);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(Batchcreate));
            }

            existing.BatchName = model.BatchName!.Trim();
            existing.TeacherId = model.TeacherId;
            existing.classmasterid = model.classmasterid;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Batch updated successfully!";
            return RedirectToAction(nameof(Batchcreate));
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

            var b = await _db.BatchMasters
                .FirstOrDefaultAsync(x => x.Batchid == id && x.TuitionId == tid);

            if (b != null)
            {
                b.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Batch deleted successfully!";
            }
            return RedirectToAction(nameof(Batchcreate));
        }

        // ---------------------------------------------------------
        // HELPERS
        // ---------------------------------------------------------
        private async Task Validate(BatchMaster model, int tid, int selfId)
        {
            if (string.IsNullOrWhiteSpace(model.BatchName))
                ModelState.AddModelError("BatchName", "Batch name is required.");

            if (model.classmasterid <= 0)
                ModelState.AddModelError("classmasterid", "Please select a class.");
            else if (!await ClassExists(tid, model.classmasterid))
                ModelState.AddModelError("classmasterid", "Selected class is not valid.");

            if (!string.IsNullOrWhiteSpace(model.BatchName))
            {
                string name = model.BatchName.Trim();
                bool dup = await _db.BatchMasters.AnyAsync(x =>
                    x.TuitionId == tid && x.Active == 1 && x.Batchid != selfId &&
                    x.classmasterid == model.classmasterid && x.BatchName == name);
                if (dup)
                    ModelState.AddModelError("BatchName", "This batch already exists in the selected class.");
            }

            // Teacher (optional) - isi tuition ka active teacher hona chahiye
            if (model.TeacherId.HasValue)
            {
                bool ok = await _db.Teachermasters.AnyAsync(t =>
                    t.TeacherId == model.TeacherId && t.TuitionId == tid && t.Active == 1);
                if (!ok)
                    ModelState.AddModelError("TeacherId", "Selected teacher is not valid.");
            }
        }

        private Task<bool> ClassExists(int tid, int classId)
        {
            return _db.ClassMasters.AnyAsync(c => c.classmasterid == classId && c.TuitionId == tid && c.Active == 1);
        }

        private async Task LoadData(int tid)
        {
            // Batch list (class ka naam + teacher ka naam saath mein)
            ViewBag.BatchList = await (
                from b in _db.BatchMasters.AsNoTracking()
                where b.TuitionId == tid && b.Active == 1
                join tch in _db.Teachermasters.AsNoTracking() on b.TeacherId equals tch.TeacherId into tj
                from tch in tj.DefaultIfEmpty()
                orderby b.Batchid descending
                select new BatchRow
                {
                    Batchid = b.Batchid,
                    BatchName = b.BatchName,
                    ClassName = b.ClassMaster != null ? b.ClassMaster.classname : "",
                    TeacherName = tch != null ? (tch.FirstName + " " + (tch.LastName ?? "")).Trim() : ""
                }
            ).ToListAsync();

            // Class dropdown
            ViewBag.Classes = await _db.ClassMasters
                .AsNoTracking()
                .Where(c => c.TuitionId == tid && c.Active == 1)
                .OrderBy(c => c.classorder).ThenBy(c => c.classname)
                .Select(c => new SelectListItem { Value = c.classmasterid.ToString(), Text = c.classname })
                .ToListAsync();

            // Teacher dropdown
            ViewBag.Teachers = await _db.Teachermasters
                .AsNoTracking()
                .Where(t => t.TuitionId == tid && t.Active == 1)
                .OrderBy(t => t.FirstName)
                .Select(t => new SelectListItem
                {
                    Value = t.TeacherId.ToString(),
                    Text = (t.FirstName + " " + (t.LastName ?? "")).Trim()
                })
                .ToListAsync();
        }
    }

    // List ke liye halka row class
    public class BatchRow
    {
        public int Batchid { get; set; }
        public string? BatchName { get; set; }
        public string? TeacherName { get; set; }
        public string? ClassName { get; set; }
    }
}
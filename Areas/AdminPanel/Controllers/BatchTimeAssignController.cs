using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class BatchTimeAssignController : Controller
    {
        private readonly AppDbContext _db;

        public BatchTimeAssignController(AppDbContext db)
        {
            _db = db;
        }

        // ---------------------------------------------------------
        // LIST + ADD/EDIT POPUP PAGE
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> BatchTimeAssign()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadData(tid.Value);
            return View(new Batchtimeassign());
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTime(Batchtimeassign model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            await Validate(model, tid.Value, 0);

            if (!ModelState.IsValid)
            {
                await LoadData(tid.Value);
                return View("BatchTimeAssign", model);
            }

            model.BatchTimeid = 0;
            model.Active = 1;
            _db.Batchtimeassigns.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Batch time added successfully!";
            return RedirectToAction(nameof(BatchTimeAssign));
        }

        // ---------------------------------------------------------
        // EDIT POPUP DATA (JSON)
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetTime(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var x = await _db.Batchtimeassigns
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.BatchTimeid == id && a.TuitionId == tid && a.Active == 1);

            if (x == null) return NotFound();

            return Json(new
            {
                x.BatchTimeid,
                x.Batchid,
                StartTime = x.StartTime.ToString(@"hh\:mm"),
                EndTime = x.EndTime.ToString(@"hh\:mm"),
                x.TimeZoneId
            });
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTime(Batchtimeassign model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            var existing = await _db.Batchtimeassigns
                .FirstOrDefaultAsync(a => a.BatchTimeid == model.BatchTimeid && a.TuitionId == tid && a.Active == 1);
            if (existing == null) return NotFound();

            await Validate(model, tid.Value, model.BatchTimeid);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(BatchTimeAssign));
            }

            existing.Batchid = model.Batchid;
            existing.StartTime = model.StartTime;
            existing.EndTime = model.EndTime;
            existing.TimeZoneId = model.TimeZoneId;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Batch time updated successfully!";
            return RedirectToAction(nameof(BatchTimeAssign));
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

            var x = await _db.Batchtimeassigns
                .FirstOrDefaultAsync(a => a.BatchTimeid == id && a.TuitionId == tid);

            if (x != null)
            {
                x.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Batch time deleted successfully!";
            }
            return RedirectToAction(nameof(BatchTimeAssign));
        }

        // ---------------------------------------------------------
        // HELPERS
        // ---------------------------------------------------------
        private async Task Validate(Batchtimeassign model, int tid, int selfId)
        {
            // Batch
            if (!model.Batchid.HasValue || model.Batchid <= 0)
                ModelState.AddModelError("Batchid", "Please select a batch.");
            else
            {
                bool ok = await _db.BatchMasters.AnyAsync(b =>
                    b.Batchid == model.Batchid && b.TuitionId == tid && b.Active == 1);
                if (!ok)
                    ModelState.AddModelError("Batchid", "Selected batch is not valid.");
            }

            // Time zone
            if (string.IsNullOrWhiteSpace(model.TimeZoneId))
                ModelState.AddModelError("TimeZoneId", "Please select a time zone.");
            else if (!TzExists(model.TimeZoneId))
                ModelState.AddModelError("TimeZoneId", "Selected time zone is not valid.");

            // Time range
            if (model.EndTime <= model.StartTime)
                ModelState.AddModelError("EndTime", "End time must be after start time.");

            // Duplicate (same batch + same time + same zone)
            if (model.Batchid.HasValue && !string.IsNullOrWhiteSpace(model.TimeZoneId))
            {
                bool dup = await _db.Batchtimeassigns.AnyAsync(a =>
                    a.TuitionId == tid && a.Active == 1 && a.BatchTimeid != selfId &&
                    a.Batchid == model.Batchid && a.StartTime == model.StartTime &&
                    a.EndTime == model.EndTime && a.TimeZoneId == model.TimeZoneId);
                if (dup)
                    ModelState.AddModelError("StartTime", "This batch time already exists.");
            }
        }

        private static bool TzExists(string id)
        {
            try { TimeZoneInfo.FindSystemTimeZoneById(id); return true; }
            catch { return false; }
        }

        private static string TzName(string? id)
        {
            if (string.IsNullOrEmpty(id)) return "";
            try { return TimeZoneInfo.FindSystemTimeZoneById(id).DisplayName; }
            catch { return id; }
        }

        private static string Fmt(TimeSpan t)
        {
            return DateTime.Today.Add(t).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        }

        private static string DefaultTz()
        {
            foreach (var id in new[] { "India Standard Time", "Asia/Kolkata" })
                if (TzExists(id)) return id;
            return TimeZoneInfo.Local.Id;
        }

        private async Task LoadData(int tid)
        {
            // List (batch + class ka naam saath mein)
            var rows = await (
                from bt in _db.Batchtimeassigns.AsNoTracking()
                where bt.TuitionId == tid && bt.Active == 1
                join bm in _db.BatchMasters.AsNoTracking() on bt.Batchid equals bm.Batchid into bj
                from bm in bj.DefaultIfEmpty()
                orderby bt.BatchTimeid descending
                select new BatchTimeRow
                {
                    BatchTimeid = bt.BatchTimeid,
                    BatchName = bm != null ? bm.BatchName : "",
                    ClassName = bm != null && bm.ClassMaster != null ? bm.ClassMaster.classname : "",
                    Start = bt.StartTime,
                    End = bt.EndTime,
                    TimeZoneId = bt.TimeZoneId
                }
            ).ToListAsync();

            foreach (var r in rows)
            {
                r.TimeText = Fmt(r.Start) + " - " + Fmt(r.End);
                r.TimeZoneName = TzName(r.TimeZoneId);
            }
            ViewBag.TimeList = rows;

            // Batch dropdown: "Class - Batch"
            ViewBag.Batches = await _db.BatchMasters
                .AsNoTracking()
                .Where(b => b.TuitionId == tid && b.Active == 1)
                .OrderBy(b => b.BatchName)
                .Select(b => new SelectListItem
                {
                    Value = b.Batchid.ToString(),
                    Text = (b.ClassMaster != null ? b.ClassMaster.classname + " - " : "") + b.BatchName
                })
                .ToListAsync();

            // Time zone dropdown (poori duniya ke zones)
            ViewBag.TimeZones = TimeZoneInfo.GetSystemTimeZones()
                .OrderBy(z => z.BaseUtcOffset)
                .ThenBy(z => z.DisplayName)
                .Select(z => new SelectListItem { Value = z.Id, Text = z.DisplayName })
                .ToList();

            ViewBag.DefaultTz = DefaultTz();
        }
    }

    public class BatchTimeRow
    {
        public int BatchTimeid { get; set; }
        public string? BatchName { get; set; }
        public string? ClassName { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public string? TimeZoneId { get; set; }
        public string? TimeText { get; set; }
        public string? TimeZoneName { get; set; }
    }
}
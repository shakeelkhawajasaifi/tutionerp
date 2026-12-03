using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CreateTimeTableController : Controller
    {
        private readonly AppDbContext _db;

        public CreateTimeTableController(AppDbContext db)
        {
            _db = db;
        }

        // Week order me days
        private static readonly string[] WeekDays =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };

        // ---------------------------------------------------------
        // LIST & LOAD DROPDOWNS
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> CreateTimeTable()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            await LoadData(tid.Value);
            return View(new Createtimetable());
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
        public async Task<IActionResult> CreateTimeTable(Createtimetable model, int TempClassId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            model.TuitionId = tid.Value;
            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            await ValidateTimetable(model, tid.Value, 0);

            if (!ModelState.IsValid)
            {
                await LoadData(tid.Value);
                ViewBag.SelectedClassId = TempClassId;    // error par class re-select rahe
                ViewBag.SelectedDay = model.Timetableday; // error par day re-select rahe
                return View(model);
            }

            model.TimetableId = 0;
            model.Active = 1;
            _db.Createtimetables.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Timetable created successfully!";
            return RedirectToAction(nameof(CreateTimeTable));
        }

        // ---------------------------------------------------------
        // EDIT: GET DATA
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetTimeTable(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Unauthorized();

            var tt = await _db.Createtimetables
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TimetableId == id && t.TuitionId == tid && t.Active == 1);

            if (tt == null) return NotFound();

            var batch = await _db.BatchMasters.FirstOrDefaultAsync(b => b.Batchid == tt.Batchid);
            int classId = batch?.classmasterid ?? 0;

            return Json(new
            {
                tt.TimetableId,
                tt.Timetableday,
                ClassId = classId,
                tt.Batchid
            });
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTimeTable(Createtimetable model)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            ModelState.Remove("TuitionId");
            ModelState.Remove("Tuition");

            var existing = await _db.Createtimetables
                .FirstOrDefaultAsync(t => t.TimetableId == model.TimetableId && t.TuitionId == tid && t.Active == 1);

            if (existing == null) return NotFound();

            await ValidateTimetable(model, tid.Value, model.TimetableId);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Update failed: " + errors;
                return RedirectToAction(nameof(CreateTimeTable));
            }

            existing.Timetableday = model.Timetableday;
            existing.Batchid = model.Batchid;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Timetable updated successfully!";
            return RedirectToAction(nameof(CreateTimeTable));
        }

        // ---------------------------------------------------------
        // DELETE (soft)
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var tt = await _db.Createtimetables
                .FirstOrDefaultAsync(t => t.TimetableId == id && t.TuitionId == tid);

            if (tt != null)
            {
                tt.Active = 0;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Timetable deleted successfully!";
            }
            return RedirectToAction(nameof(CreateTimeTable));
        }

        // ---------------------------------------------------------
        // HELPERS
        // ---------------------------------------------------------
        private async Task ValidateTimetable(Createtimetable model, int tid, int selfId)
        {
            if (string.IsNullOrWhiteSpace(model.Timetableday))
                ModelState.AddModelError("Timetableday", "Please select a day.");

            if (!model.Batchid.HasValue || model.Batchid <= 0)
                ModelState.AddModelError("Batchid", "Please select a batch.");

            if (!string.IsNullOrWhiteSpace(model.Timetableday) && model.Batchid.HasValue && model.Batchid > 0)
            {
                bool dup = await _db.Createtimetables.AnyAsync(t =>
                    t.TuitionId == tid && t.Active == 1 && t.TimetableId != selfId &&
                    t.Timetableday == model.Timetableday && t.Batchid == model.Batchid);

                if (dup)
                    ModelState.AddModelError("Timetableday", "This day's timetable for the selected batch already exists.");
            }
        }

        private async Task LoadData(int tid)
        {
            // Timetable + Batch + Class + (Batch ke Subject-Teacher mappings se bind)
            var rows = await (
                from t in _db.Createtimetables.AsNoTracking()
                where t.TuitionId == tid && t.Active == 1
                join b in _db.BatchMasters.AsNoTracking() on t.Batchid equals b.Batchid into bj
                from b in bj.DefaultIfEmpty()
                join c in _db.ClassMasters.AsNoTracking() on b.classmasterid equals c.classmasterid into cj
                from c in cj.DefaultIfEmpty()
                join m in _db.Subjectterachermappings.AsNoTracking().Where(x => x.Active == 1)
                    on t.Batchid equals m.Batchid into mj
                from m in mj.DefaultIfEmpty()
                join s in _db.Subjectmasters.AsNoTracking() on m.subjectId equals s.subjectId into sj
                from s in sj.DefaultIfEmpty()
                join tr in _db.Teachermasters.AsNoTracking() on m.TeacherId equals tr.TeacherId into trj
                from tr in trj.DefaultIfEmpty()
                select new TimeTableRow
                {
                    TimetableId = t.TimetableId,
                    Day = t.Timetableday,
                    ClassName = c != null ? c.classname : "",
                    BatchName = b != null ? b.BatchName : "",
                    SubjectName = s != null ? s.subjectName : "-",
                    TeacherName = tr != null ? tr.FirstName + " " + (tr.LastName ?? "") : "-"
                }
            ).ToListAsync();

            // Day order (Monday → Sunday), phir batch, phir subject
            var dayIdx = new Dictionary<string, int>();
            for (int i = 0; i < WeekDays.Length; i++) dayIdx[WeekDays[i]] = i;

            rows = rows
                .OrderBy(r => dayIdx.TryGetValue(r.Day ?? "", out int di) ? di : 99)
                .ThenBy(r => r.BatchName)
                .ThenBy(r => r.SubjectName)
                .ToList();

            ViewBag.TimetableList = rows;

            ViewBag.Days = WeekDays.Select(d => new SelectListItem { Value = d, Text = d }).ToList();

            ViewBag.Classes = await _db.ClassMasters.AsNoTracking()
                .Where(c => c.TuitionId == tid && c.Active == 1)
                .Select(c => new SelectListItem { Value = c.classmasterid.ToString(), Text = c.classname })
                .ToListAsync();
        }
    }

    public class TimeTableRow
    {
        public int TimetableId { get; set; }
        public string? Day { get; set; }
        public string? ClassName { get; set; }
        public string? BatchName { get; set; }
        public string? SubjectName { get; set; }
        public string? TeacherName { get; set; }
    }
}
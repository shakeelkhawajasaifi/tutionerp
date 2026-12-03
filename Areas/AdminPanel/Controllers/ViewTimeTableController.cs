using ErpsoftwareTution.Areas.Data;
using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ViewTimeTableController : Controller
    {
        private readonly AppDbContext _db;
        public ViewTimeTableController(AppDbContext db) { _db = db; }

        private static readonly string[] WeekDays =
            { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        [HttpGet]
        public async Task<IActionResult> ViewTimeTable(int? classId, int? batchId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            var vm = new TimeTableViewVM();

            vm.Tuition = await _db.Tuitionmasters.AsNoTracking()
                .FirstOrDefaultAsync(t => t.TuitionId == tid.Value);

            vm.Classes = await _db.ClassMasters.AsNoTracking()
                .Where(c => c.TuitionId == tid.Value && c.Active == 1)
                .OrderBy(c => c.classorder)
                .Select(c => new SelectListItem { Value = c.classmasterid.ToString(), Text = c.classname })
                .ToListAsync();

            vm.ClassId = classId ?? 0;
            vm.BatchId = batchId ?? 0;

            // Class select hai to uske batches (dropdown refill ke liye)
            if (vm.ClassId > 0)
            {
                vm.Batches = await _db.BatchMasters.AsNoTracking()
                    .Where(b => b.classmasterid == vm.ClassId && b.TuitionId == tid.Value && b.Active == 1)
                    .OrderBy(b => b.BatchName)
                    .Select(b => new SelectListItem { Value = b.Batchid.ToString(), Text = b.BatchName })
                    .ToListAsync();
            }

            // Search hua hai (class + batch dono) to timetable banao
            if (vm.ClassId > 0 && vm.BatchId > 0)
            {
                vm.Searched = true;
                vm.ClassName = vm.Classes.FirstOrDefault(c => c.Value == vm.ClassId.ToString())?.Text ?? "";
                vm.BatchName = vm.Batches.FirstOrDefault(b => b.Value == vm.BatchId.ToString())?.Text ?? "";

                // Is batch ke timetable days
                var days = await _db.Createtimetables.AsNoTracking()
                    .Where(t => t.TuitionId == tid.Value && t.Active == 1 && t.Batchid == vm.BatchId)
                    .Select(t => t.Timetableday)
                    .Distinct()
                    .ToListAsync();

                // Is batch ke subject-teacher mappings

                var entries = await (
                    from m in _db.Subjectterachermappings.AsNoTracking()
                    where m.Active == 1 && m.Batchid == vm.BatchId
                    join s in _db.Subjectmasters.AsNoTracking() on m.subjectId equals s.subjectId into sj
                    from s in sj.DefaultIfEmpty()
                    join tr in _db.Teachermasters.AsNoTracking() on m.TeacherId equals tr.TeacherId into trj
                    from tr in trj.DefaultIfEmpty()
                    select new TtEntry
                    {
                        Subject = s != null ? s.subjectName : "-",
                        Teacher = tr != null ? tr.FirstName + " " + (tr.LastName ?? "") : "-"
                    }
                ).ToListAsync();

                entries = entries.OrderBy(e => e.Subject).ToList();

                vm.Days = days
                    .OrderBy(d => Array.IndexOf(WeekDays, d))
                    .Select(d => new TtDay { Day = d, Items = entries })
                    .ToList();
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetBatches(int classId)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return Json(new List<object>());

            var batches = await _db.BatchMasters.AsNoTracking()
                .Where(b => b.classmasterid == classId && b.TuitionId == tid.Value && b.Active == 1)
                .OrderBy(b => b.BatchName)
                .Select(b => new { value = b.Batchid, text = b.BatchName })
                .ToListAsync();

            return Json(batches);
        }
    }

    public class TtEntry { public string Subject { get; set; } = ""; public string Teacher { get; set; } = ""; }
    public class TtDay { public string Day { get; set; } = ""; public List<TtEntry> Items { get; set; } = new(); }

    public class TimeTableViewVM
    {
        public Tuitionmaster? Tuition { get; set; }
        public List<SelectListItem> Classes { get; set; } = new();
        public List<SelectListItem> Batches { get; set; } = new();
        public int ClassId { get; set; }
        public int BatchId { get; set; }
        public string ClassName { get; set; } = "";
        public string BatchName { get; set; } = "";
        public bool Searched { get; set; }
        public List<TtDay> Days { get; set; } = new();
    }
}
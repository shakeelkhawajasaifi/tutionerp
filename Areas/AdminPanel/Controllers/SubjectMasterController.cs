using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class SubjectMasterController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public SubjectMasterController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> CreateSubject(int? editid)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");

            ViewBag.SubjectList = await _appDbContext.Subjectmasters
               .Where(c => c.TuitionId == sessionTuitionId && c.Active == 1)
               .OrderBy(c => c.subjectId)
               .ToListAsync();

            Subjectmaster model = new Subjectmaster();
            model.subjectcode = GenerateRandomSubjectCode();

            if (editid.HasValue && editid > 0)
            {
                model = await _appDbContext.Subjectmasters.FirstOrDefaultAsync(e => e.subjectId == editid && e.TuitionId == sessionTuitionId);

                if (model == null)
                {
                    return NotFound();
                }

                ViewBag.editid = true;
            }
            else
            {
                ViewBag.editid = false;
            }

            return View(model);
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

        [HttpPost]
        public async Task<IActionResult> CreateSubject(Subjectmaster subjectmaster)
        {

            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");
            subjectmaster.TuitionId = sessionTuitionId.Value;
            ModelState.Remove("TuitionId");
            if (ModelState.IsValid)
            {
                if (subjectmaster.subjectId == 0)
                {
                    bool exist = await _appDbContext.Subjectmasters
                      .AnyAsync(x => x.subjectName == subjectmaster.subjectName && x.TuitionId == sessionTuitionId && x.Active == 1 && x.subjectcode == subjectmaster.subjectcode);
                    if (!exist)
                    {
                        subjectmaster.Active = 1;
                        _appDbContext.Subjectmasters.Add(subjectmaster);
                        await _appDbContext.SaveChangesAsync();
                    }
                       
                    ModelState.AddModelError("", "This Subject  Name already exists!");
                }
                else
                {
                    bool exist = await _appDbContext.Subjectmasters
                       .AnyAsync(x => x.subjectName == subjectmaster.subjectName && x.TuitionId == sessionTuitionId && x.Active == 1 && x.subjectId != subjectmaster.subjectId && x.subjectcode == subjectmaster.subjectcode);

                    if (!exist)
                    {
                        _appDbContext.Subjectmasters.Update(subjectmaster);
                        await _appDbContext.SaveChangesAsync();
                        TempData["Success"] = "Subject updated successfully!";
                        return RedirectToAction("createclass");
                    }

                    ModelState.AddModelError("", "This Subject Name already exists!");

                }
            }

            ViewBag.ClassList = await _appDbContext.Subjectmasters
              .Where(c => c.TuitionId == sessionTuitionId && c.Active == 1)
              .OrderBy(c => c.subjectId)
              .ToListAsync();

            ViewBag.IsEdit = subjectmaster.subjectId > 0;

            return View(subjectmaster);



        }
        public async Task<IActionResult> Delete(int id)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");

            var subjectData = await _appDbContext.Subjectmasters
                .FirstOrDefaultAsync(c => c.subjectId == id && c.TuitionId == sessionTuitionId);

            if (subjectData != null)
            {
                subjectData.Active = 0;
                _appDbContext.Subjectmasters.Update(subjectData);
                await _appDbContext.SaveChangesAsync();
                TempData["Success"] = "Subject deleted successfully!";
            }

            return RedirectToAction("CreateSubject");
        }

    }
}

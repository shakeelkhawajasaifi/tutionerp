using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ClassMasterController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public ClassMasterController(AppDbContext context)
        {
            _appDbContext = context;
        }

        // GET: Ek hi page par Form aur List dono dikhane ke liye
        [HttpGet]
        public async Task<IActionResult> createclass(int? editId)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            //if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");

            // Niche List dikhane ke liye data ViewBag me daal diya
            ViewBag.ClassList = await _appDbContext.ClassMasters
                .Where(c => c.TuitionId == sessionTuitionId && c.Active == 1)
                .OrderBy(c => c.classorder)
                .ToListAsync();

            ClassMaster model = new ClassMaster();

            // Agar user ne 'Edit' button par click kiya hai, toh form me purana data bhar do
            if (editId.HasValue && editId > 0)
            {
                model = await _appDbContext.ClassMasters
                           .FirstOrDefaultAsync(c => c.classmasterid == editId && c.TuitionId == sessionTuitionId);

                if (model == null) return NotFound();

                ViewBag.IsEdit = true; // Form ko batane ke liye ki ab Edit karna hai
            }
            else
            {
                ViewBag.IsEdit = false; // Normal Create mode
            }

            return View(model);
        }

        // POST: Naya Create karna ya Purana Edit save karna
        [HttpPost]
        public async Task<IActionResult> createclass(ClassMaster classMaster)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");

            classMaster.TuitionId = sessionTuitionId.Value;
            ModelState.Remove("TuitionId");

            if (ModelState.IsValid)
            {
                if (classMaster.classmasterid == 0)
                {
                    // CREATE LOGIC
                    bool exist = await _appDbContext.ClassMasters
                        .AnyAsync(x => x.classname == classMaster.classname && x.TuitionId == sessionTuitionId && x.Active == 1);

                    if (!exist)
                    {
                        classMaster.Active = 1;
                        classMaster.createdAt = DateTime.UtcNow;
                        _appDbContext.ClassMasters.Add(classMaster);
                        await _appDbContext.SaveChangesAsync();
                        TempData["Success"] = "Class created successfully!";
                        return RedirectToAction("createclass");
                    }
                    ModelState.AddModelError("", "This Class Name already exists!");
                }
                else
                {
                    // EDIT LOGIC
                    bool exist = await _appDbContext.ClassMasters
                        .AnyAsync(x => x.classname == classMaster.classname && x.TuitionId == sessionTuitionId && x.Active == 1 && x.classmasterid != classMaster.classmasterid);

                    if (!exist)
                    {
                        _appDbContext.ClassMasters.Update(classMaster);
                        await _appDbContext.SaveChangesAsync();
                        TempData["Success"] = "Class updated successfully!";
                        return RedirectToAction("createclass");
                    }
                    ModelState.AddModelError("", "This Class Name already exists!");
                }
            }

         
            ViewBag.ClassList = await _appDbContext.ClassMasters
                .Where(c => c.TuitionId == sessionTuitionId && c.Active == 1)
                .OrderBy(c => c.classorder)
                .ToListAsync();

            ViewBag.IsEdit = classMaster.classmasterid > 0;
            return View(classMaster);
        }

        // SOFT DELETE                   
        public async Task<IActionResult> Delete(int id)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");
            if (sessionTuitionId == null) return RedirectToAction("Login", "Adminlogin");

            var classData = await _appDbContext.ClassMasters
                .FirstOrDefaultAsync(c => c.classmasterid == id && c.TuitionId == sessionTuitionId);

            if (classData != null)
            {
                classData.Active = 0; 
                _appDbContext.ClassMasters.Update(classData);
                await _appDbContext.SaveChangesAsync();
                TempData["Success"] = "Class deleted successfully!";
            }

            return RedirectToAction("createclass");
        }
    }
}
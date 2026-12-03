using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class AdminLoginController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public AdminLoginController(AppDbContext context)
        {
            _appDbContext = context;
        }

        // GET: Registration form aur List dikhao
        [HttpGet]
        public async Task<IActionResult> Registration()
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login", "Adminlogin");

            // List load karein
            ViewBag.AdminList = await _appDbContext.Adminlogins
                .AsNoTracking()
                .Where(x => x.TuitionId == tid.Value)
                .OrderByDescending(x => x.AdminId)
                .ToListAsync();

            return View(new Adminlogin());
        }

        // GET: Login form dikhao
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Registration save karo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(Adminlogin adminmodel)
        {
            int? sessionTuitionId = HttpContext.Session.GetInt32("TutionId");

            if (sessionTuitionId == null || sessionTuitionId == 0)
            {
                ModelState.AddModelError("", "Session expired or unauthorized! Please login first.");
                return RedirectToAction("Login");
            }

            adminmodel.TuitionId = sessionTuitionId.Value;
            ModelState.Remove("TuitionId");

            if (await _appDbContext.Adminlogins.AnyAsync(x => x.Email == adminmodel.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
            }

            if (!ModelState.IsValid)
            {
                // Agar error aaye to list wapas load karein
                ViewBag.AdminList = await _appDbContext.Adminlogins
                    .AsNoTracking()
                    .Where(x => x.TuitionId == sessionTuitionId.Value)
                    .OrderByDescending(x => x.AdminId)
                    .ToListAsync();
                return View(adminmodel);
            }

            adminmodel.Password = BCrypt.Net.BCrypt.HashPassword(adminmodel.Password);
            _appDbContext.Adminlogins.Add(adminmodel);
            await _appDbContext.SaveChangesAsync();

            TempData["Success"] = "Admin registered successfully!";
            return RedirectToAction(nameof(Registration));
        }

        // DELETE (Soft Delete ya Hard Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int? tid = HttpContext.Session.GetInt32("TutionId");
            if (tid == null) return RedirectToAction("Login");

            var admin = await _appDbContext.Adminlogins.FirstOrDefaultAsync(x => x.AdminId == id && x.TuitionId == tid);
            if (admin != null)
            {
                _appDbContext.Adminlogins.Remove(admin);
                await _appDbContext.SaveChangesAsync();
                TempData["Success"] = "Admin deleted successfully!";
            }
            return RedirectToAction(nameof(Registration));
        }

        // POST: Login check karo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginView loginmodel)
        {
            if (!ModelState.IsValid)
                return View(loginmodel);

            var user = await _appDbContext.Adminlogins
                            .FirstOrDefaultAsync(x => x.Email == loginmodel.Email);

            if (user == null || string.IsNullOrEmpty(user.Password) ||
                !BCrypt.Net.BCrypt.Verify(loginmodel.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(loginmodel);
            }

            HttpContext.Session.SetString("AdminEmail", user.Email);
            HttpContext.Session.SetInt32("TutionId", user.TuitionId);
            return RedirectToAction("Dashboard", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
using ErpsoftwareTution.Areas.Data;
using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpsoftwareTution.Areas.Superbackoffice.Controllers
{
    [Area("Superbackoffice")]
    public class TuitionRegistrationController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public TuitionRegistrationController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> TuitionRegistration()
        {
            // Country Dropdown load karein
            ViewBag.Countries = await _appDbContext.CountryMasters
                .AsNoTracking()
                .OrderBy(c => c.CountryName)
                .Select(c => new SelectListItem { Value = c.CountryId.ToString(), Text = c.CountryName })
                .ToListAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TuitionRegistration(AdminTuitionRegistrartion tuitionmaster)
        {
            // Agar validation fail ho jaye to dropdown wapas load karein
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = await _appDbContext.CountryMasters
                    .AsNoTracking()
                    .OrderBy(c => c.CountryName)
                    .Select(c => new SelectListItem { Value = c.CountryId.ToString(), Text = c.CountryName })
                    .ToListAsync();
                return View(tuitionmaster);
            }

            bool exist = await _appDbContext.Tuitionmasters.AnyAsync(e => e.TuitionName == tuitionmaster.Tuition.TuitionName);

            if (exist)
            {
                ModelState.AddModelError("", "Tuition already exists");
                ViewBag.Countries = await _appDbContext.CountryMasters
                    .AsNoTracking().OrderBy(c => c.CountryName)
                    .Select(c => new SelectListItem { Value = c.CountryId.ToString(), Text = c.CountryName }).ToListAsync();
                return View(tuitionmaster);
            }

            if (tuitionmaster.Tuition.Logo == null) tuitionmaster.Tuition.Logo = "";
            if (tuitionmaster.Tuition.Website == null) tuitionmaster.Tuition.Website = "";
            if (tuitionmaster.Tuition.RegistrationNumber == null) tuitionmaster.Tuition.RegistrationNumber = "";

            _appDbContext.Tuitionmasters.Add(tuitionmaster.Tuition);
            await _appDbContext.SaveChangesAsync();

            tuitionmaster.Admin.TuitionId = tuitionmaster.Tuition.TuitionId;
            tuitionmaster.Admin.Password = BCrypt.Net.BCrypt.HashPassword(tuitionmaster.Admin.Password);

            _appDbContext.Adminlogins.Add(tuitionmaster.Admin);
            await _appDbContext.SaveChangesAsync();

            TempData["Success"] = "Tuition and Admin Registration successful!";

            return RedirectToAction("TuitionRegistration");
        }

        // 🔥 States load karne ke liye API (AJAX call karega)
        [HttpGet]
        public async Task<IActionResult> GetStates(int countryId)
        {
            var states = await _appDbContext.StateMasters
                .AsNoTracking()
                .Where(s => s.CountryId == countryId)
                .OrderBy(s => s.StateName)
                .Select(s => new { id = s.StateId, name = s.StateName })
                .ToListAsync();

            return Json(states);
        }
    }
}
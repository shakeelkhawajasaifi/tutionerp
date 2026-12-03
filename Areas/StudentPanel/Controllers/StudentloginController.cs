using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;

using Microsoft.AspNetCore.Authentication;              // ← Ye naya add karo
using Microsoft.AspNetCore.Authentication.Cookies;       // ← Ye naya add karo
using Microsoft.AspNetCore.Authentication.Google;

namespace ErpsoftwareTution.Areas.StudentPanel.Controllers
{
    [Area("StudentPanel")]
    public class StudentloginController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public StudentloginController(AppDbContext context)
        {
            _appDbContext = context;
        }

       
      

        
       

        public IActionResult Studentlogin()
        {
            return View("Studentlogin");
        }

        // POST: Login check
        [HttpPost]
        public async Task<IActionResult> Studentlogin(Viewstulogin loginModel)
        {
            if (!ModelState.IsValid)
                return View(loginModel);

            var user = await _appDbContext.StudentRegistrations
                            .FirstOrDefaultAsync(x => x.Email == loginModel.Email);

            if (user == null || string.IsNullOrEmpty(user.Password) ||
                !BCrypt.Net.BCrypt.Verify(loginModel.Password, user.Password))
            {
                ModelState.AddModelError("Password", "Invalid Email or Password");
                return View(loginModel);
            }

            HttpContext.Session.SetString("StudentEmail", user.Email);
            return RedirectToAction("Dashboard", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Studentlogin");
        }
    }
}
using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.Data;
using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ErpsoftwareTution.Areas.Superbackoffice.Controllers
{
    [Area("Superbackoffice")]
    public class SuperBackofficeloginController : Controller
    {
        private readonly AppDbContext _appDbContext;
        public SuperBackofficeloginController(AppDbContext context)
        {
            _appDbContext = context;
        }
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(SuperBackoffice subacklogin)
        {
            if (!ModelState.IsValid)
            {
                return View(subacklogin);
            }

            bool exist = await _appDbContext.SuperBackoffices.AnyAsync(e => e.Email == subacklogin.Email);
            if (exist)
            {
                ModelState.AddModelError("", "Email already exists");
                return View(subacklogin);
            }
            subacklogin.Password = BCrypt.Net.BCrypt.HashPassword(subacklogin.Password);
            _appDbContext.SuperBackoffices.Add(subacklogin);
            await _appDbContext.SaveChangesAsync();

            TempData["Success"] = "Registration successful! Please login.";
            return RedirectToAction("login");


        }

        [HttpPost]
        public async Task<IActionResult> Login(Viewbacklogin loginmodel)
        {
            if (!ModelState.IsValid)
                return View(loginmodel);

            var user = await _appDbContext.SuperBackoffices
                            .FirstOrDefaultAsync(x => x.Email == loginmodel.Email);

            if (user == null || string.IsNullOrEmpty(user.Password) ||
                !BCrypt.Net.BCrypt.Verify(loginmodel.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(loginmodel);
            }

            HttpContext.Session.SetString("SuperBackEmail", user.Email);
            return RedirectToAction("Dashboard", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}


using Microsoft.AspNetCore.Mvc;

namespace ErpsoftwareTution.Areas.Superbackoffice.Controllers
{
    [Area("Superbackoffice")]
    public class DashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("SuperBackEmail");

            if (string.IsNullOrEmpty(email))
            {
                ///====== Session nahi hai, matlab login nahi kiya — wapas login page bhejo====///
                return RedirectToAction("Login", "login", new { area = "Superbackoffice" });
            }

            ViewBag.SuperBackEmail = email;
            return View();
        }



    }
}

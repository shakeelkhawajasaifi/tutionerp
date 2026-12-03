using Microsoft.AspNetCore.Mvc;

namespace ErpsoftwareTution.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class DashboardController : Controller
    {
        // GET: /StudentPanel/Dashboard/Dashboard
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("AdminEmail");

            if (string.IsNullOrEmpty(email))
            {
             ///====== Session nahi hai, matlab login nahi kiya — wapas login page bhejo====///
                return RedirectToAction("Login", "Adminlogin", new { area = "AdminPanel" });
            }

            ViewBag.AdminEmail = email;
            return View();
        }
    }
}
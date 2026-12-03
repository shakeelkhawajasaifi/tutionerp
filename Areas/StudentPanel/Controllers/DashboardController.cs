using Microsoft.AspNetCore.Mvc;

namespace ErpsoftwareTution.Areas.StudentPanel.Controllers
{
    [Area("StudentPanel")]
    public class DashboardController : Controller
    {
        // GET: /StudentPanel/Dashboard/Dashboard
        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(email))
            {
                // Session nahi hai, matlab login nahi kiya — wapas login page bhejo
                return RedirectToAction("Studentlogin", "Studentlogin", new { area = "StudentPanel" });
            }

            ViewBag.StudentEmail = email;
            return View();
        }
    }
}
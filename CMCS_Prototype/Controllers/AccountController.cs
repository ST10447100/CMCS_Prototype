using Microsoft.AspNetCore.Mvc;

namespace CMCS_Prototype.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }

    }
}

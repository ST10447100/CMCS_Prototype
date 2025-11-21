using System.Diagnostics;
using CMCS_Prototype.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMCS_Prototype.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Mock data for testing (replace with real data from controller logic later)
            var claims = new List<Claim>
    {
        new Claim { ClaimID = 1, ModuleName = "PROG6554", FacultyName = "ICT", NumberOfSessions = 5, NumberOfHours = 10, AmountOfRate = 500, ClaimStatus = "Pending", CreatingDate = DateTime.Now.AddDays(-1), LecturerID = 101 },
        new Claim { ClaimID = 2, ModuleName = "PROG6244", FacultyName = "Engineering", NumberOfSessions = 3, NumberOfHours = 6, AmountOfRate = 450, ClaimStatus = "Approved", CreatingDate = DateTime.Now.AddDays(-5), LecturerID = 102 }
    };
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

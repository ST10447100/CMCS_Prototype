using CMCS_Prototype.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CMCS_Prototype.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller // FIX: Inherit from Controller to access ViewBag
    {
        private readonly ApplicationDbContext _context;

        public HRController(ApplicationDbContext context) => _context = context;

        public IActionResult Index()
        {
            var approved = _context.Claims
                .Where(c => c.Status == "Approved")
                .GroupBy(c => c.LecturerName)
                .Select(g => new Models.LecturerSummaryVM
                {
                    LecturerName = g.Key,
                    TotalClaims = g.Count(),
                    TotalAmount = g.Sum(c => c.TotalAmount)
                }).ToList();

            ViewBag.GrandTotal = approved.Sum(x => x.TotalAmount);
            return View(approved);
        }

        public IActionResult GeneratePayrollReport()
        {
            var approvedClaims = _context.Claims
                .Where(c => c.Status == "Approved")
                .OrderBy(c => c.LecturerName)
                .ThenBy(c => c.SubmittedDate)
                .ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Lecturer,Hours,Rate,Total,Date,Notes");

            foreach (var c in approvedClaims)
            {
                csv.AppendLine($"\"{c.LecturerName}\",{c.HoursWorked},{c.HourlyRate},{c.TotalAmount},{c.SubmittedDate:yyyy-MM-dd},\"{c.Notes}\"");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"Payroll_Report_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
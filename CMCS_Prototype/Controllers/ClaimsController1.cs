using CMCS_Prototype.Data;
using CMCS_Prototype.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CMCS_Prototype.Controllers
{
    [Authorize] // All actions require login
    public class ClaimsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ClaimsController(AppDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _hostingEnvironment = hostingEnvironment;
        }

        // Lecturer: Submit new claim + document upload
        [HttpGet]
        public IActionResult Submit()
        {
            return View(new Claim());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Claim claim, IFormFile SupportingDocument)
        {
            var user = await _userManager.GetUserAsync(User);
            claim.LecturerId = user.Id;
            claim.LecturerName = user.UserName ?? user.Email; // or fetch from Lecturer table if separate
            claim.SubmissionDate = DateTime.Now;
            claim.Status = "Pending";
            claim.TotalAmount = claim.HoursWorked * claim.HourlyRate;

            // Custom validation – you can tweak the limit
            if (claim.HoursWorked > 160)
            {
                ModelState.AddModelError("HoursWorked", "Maximum 160 hours per month. Contact HR for exceptions.");
            }

            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                // Restrict file types & size (max 10MB)
                var extension = Path.GetExtension(SupportingDocument.FileName).ToLower();
                if (extension != ".pdf" && extension != ".docx" && extension != ".xlsx" && extension != ".jpg" && extension != ".png")
                {
                    ModelState.AddModelError("SupportingDocument", "Only PDF, Word, Excel, JPG, PNG allowed.");
                }

                if (SupportingDocument.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("SupportingDocument", "File size cannot exceed 10MB.");
                }

                if (ModelState.IsValid)
                {
                    var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder); // create if not exists

                    var uniqueFileName = Guid.NewGuid() + "_" + SupportingDocument.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await SupportingDocument.CopyToAsync(stream);
                    }

                    claim.DocumentPath = "/uploads/" + uniqueFileName;
                    claim.DocumentOriginalName = SupportingDocument.FileName;
                }
            }
            else
            {
                ModelState.AddModelError("SupportingDocument", "Supporting document is required.");
            }

            if (ModelState.IsValid)
            {
                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Claim submitted successfully! Awaiting approval.";
                return RedirectToAction("MyClaims");
            }

            return View(claim);
        }

        // Lecturer sees their own claims
        public async Task<IActionResult> MyClaims()
        {
            var user = await _userManager.GetUserAsync(User);
            var claims = await _context.Claims
                .Where(c => c.LecturerId == user.Id)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            return View(claims);
        }

        // Coordinator/Manager: View all pending claims
        [Authorize(Roles = "Coordinator,Manager")]
        public async Task<IActionResult> PendingClaims()
        {
            var claims = await _context.Claims
                .Where(c => c.Status == "Pending")
                .Include(c => c.Lecturer) // if you have navigation property
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            return View(claims);
        }

        // Approve claim
        [HttpPost]
        [Authorize(Roles = "Coordinator,Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            claim.Status = "Approved";
            claim.ApprovedBy = User.Identity.Name;
            claim.ApprovalDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Claim {id} approved successfully.";
            return RedirectToAction("PendingClaims");
        }

        // Reject claim with reason (automation enhancement – reason stored)
        [HttpPost]
        [Authorize(Roles = "Coordinator,Manager")]
        public async Task<IActionResult> Reject(int id, string rejectionReason)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            if (string.IsNullOrEmpty(rejectionReason))
            {
                TempData["Error"] = "Rejection reason is required.";
                return RedirectToAction("PendingClaims");
            }

            claim.Status = "Rejected";
            claim.RejectionReason = rejectionReason;
            claim.ApprovedBy = User.Identity.Name;
            claim.ApprovalDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Claim {id} rejected.";
            return RedirectToAction("PendingClaims");
        }

        [HttpPost]
        public async Task<IActionResult> Create(Claim claim, IFormFile document)
        {
            claim.LecturerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            claim.LecturerName = User.Identity.Name;

            if (document != null)
            {
                var fileName = Path.GetFileName(document.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                    await document.CopyToAsync(stream);
                claim.SupportingDocumentPath = "/uploads/" + fileName;
            }

            claim.VerificationNotes = VerifyClaim(claim); // Auto verify on submit

            _context.Add(claim);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Claim submitted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string role) // role = "Coordinator" or "Manager"
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            if (role == "Coordinator")
            {
                if (claim.TotalAmount <= 8000 && claim.VerificationNotes.Contains("✅"))
                {
                    claim.Status = "Approved"; // Auto final approve if low risk
                    TempData["Success"] = "Claim automatically fully approved (low value + passed checks)";
                }
                else
                {
                    claim.Status = "Pending Manager";
                    TempData["Success"] = "Claim sent to Manager for final approval";
                }
            }
            else if (role == "Manager")
            {
                claim.Status = "Approved";
                TempData["Success"] = "Claim fully approved by Manager";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("PendingClaims");
        }

        // HR Only: View all approved claims + generate monthly summary report
        [Authorize(Roles = "HR,Admin")]
        public async Task<IActionResult> ApprovedClaimsReport()
        {
            var approvedClaims = await _context.Claims
                .Where(c => c.Status == "Approved")
                .Include(c => c.Lecturer)
                .OrderBy(c => c.SubmissionDate)
                .ToListAsync();

            // Automation: Calculate total payout this month
            var thisMonth = DateTime.Now.Month;
            var thisYear = DateTime.Now.Year;
            var monthlyTotal = approvedClaims
                .Where(c => c.SubmissionDate.Month == thisMonth && c.SubmissionDate.Year == thisYear)
                .Sum(c => c.TotalAmount);

            ViewBag.MonthlyTotalPayout = monthlyTotal;
            ViewBag.ReportMonth = DateTime.Now.ToString("MMMM yyyy");

            return View(approvedClaims);
        }
        private string VerifyClaim(Claim claim)
        {
            var issues = new List<string>();

            if (claim.HoursWorked > 160)
                issues.Add("⚠️ Exceeds maximum monthly hours (160)");

            if (claim.HourlyRate > 600)
                issues.Add("⚠️ Hourly rate exceeds policy limit (R600)");

            if (string.IsNullOrEmpty(claim.SupportingDocumentPath))
                issues.Add("❌ No supporting document uploaded");

            if (claim.TotalAmount > 15000)
                issues.Add("⚠️ High value claim (> R15,000+ – requires Manager approval");

            return issues.Any() ? string.Join(" | ", issues) : "✅ Passed all checks";
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace CMCS_Prototype.Models
{
    public class Claim
    {
        public int Id { get; set; }

        public string LecturerId { get; set; } // Links to AspNetUsers Id
        public string LecturerName { get; set; }

        [Required(ErrorMessage = "Hours worked is required")]
        [Range(0.5, 200, ErrorMessage = "Hours must be between 0.5 and 200")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(100, 1000, ErrorMessage = "Rate must be between R100 and R1000")]
        public decimal HourlyRate { get; set; }

        public string? Notes { get; set; }
        public string? SupportingDocumentPath { get; set; } // e.g. "/uploads/file.pdf"

        public string Status { get; set; } = "Pending Coordinator"; // Workflow states

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        // Verification flags (shown to Coordinator/Manager)
        public string VerificationNotes { get; set; } = "";
        public decimal TotalAmount { get; set; }  // change from => to normal property
        public string DocumentPath { get; internal set; }
        public string DocumentOriginalName { get; internal set; }
        public DateTime SubmissionDate { get; internal set; }
    }
}
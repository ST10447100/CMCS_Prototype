using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity; // NEW: For IdentityUser base

namespace CMCS_Prototype.Models
{
    public class User : IdentityUser<int> // Inherit for ID, Email, etc.

        {
            [PersonalData] // For GDPR-like handling
            public string Role { get; set; } = string.Empty; // "Lecturer", "Coordinator", "Manager"

            // Navigation property for claims
            public virtual ICollection<Claim>? Claims { get; set; }
        }
    
}

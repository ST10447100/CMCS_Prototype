using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;
using CMCS_Prototype.Models;
using System.Linq;
using System;

namespace CMCS_Prototype.Tests
{
    public class ClaimModelTests
    {
        private IList<ValidationResult> Validate(object model)
        {
            var ctx = new ValidationContext(model, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);
            return results;
        }

        [Fact]
        public void Claim_Requires_ModuleName_And_FacultyName_And_Status()
        {
            var claim = new Claim
            {
                NumberOfSessions = 1,
                NumberOfHours = 2,
                AmountOfRate = 100,
                CreatingDate = DateTime.UtcNow,
                LecturerID = 5,
                ModuleName = null!, // intentionally invalid
                FacultyName = null!, // intentionally invalid
                ClaimStatus = null!  // intentionally invalid
            };

            var results = Validate(claim);
            Assert.True(results.Any(r => r.MemberNames.Contains(nameof(Claim.ModuleName))));
            Assert.True(results.Any(r => r.MemberNames.Contains(nameof(Claim.FacultyName))));
            Assert.True(results.Any(r => r.MemberNames.Contains(nameof(Claim.ClaimStatus))));
        }

        [Fact]
        public void Claim_Validates_When_Required_Fields_Present()
        {
            var claim = new Claim
            {
                NumberOfSessions = 1,
                NumberOfHours = 2,
                AmountOfRate = 100,
                ModuleName = "Module A",
                FacultyName = "Faculty X",
                ClaimStatus = "Pending",
                CreatingDate = DateTime.UtcNow,
                LecturerID = 5
            };

            var results = Validate(claim);
            Assert.Empty(results);
        }
    }
}
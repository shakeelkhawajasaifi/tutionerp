using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class StudentEnrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        // 🔥 छात्र की आईडी (Foreign Key)
        [Required]
        public int StudentId { get; set; }
        [ValidateNever]
        [ForeignKey("StudentId")]
        public virtual StudentRegistration? Student { get; set; }

        // 🔥 बैच की आईडी (Foreign Key)
        [Required]
        public int BatchId { get; set; }
        [ValidateNever]
        [ForeignKey("BatchId")]
        public virtual BatchMaster? Batch { get; set; }

        // 🔥 ट्यूशन की आईडी (Multi-tenancy के लिए)
        public int TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        public decimal TotalFees { get; set; } = 0;  
        public string Status { get; set; } = "Active"; // Active, Completed, Dropped

        public int Active { get; set; } = 1;
    }
}
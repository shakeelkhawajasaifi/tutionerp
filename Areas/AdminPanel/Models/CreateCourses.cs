using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class CreateCourses
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(30)]
        public string Coursecode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public int TuitionId { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active { get; set; } = 0;
    }
}
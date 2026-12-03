using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ErpsoftwareTution.Areas.StudentPanel.Models
{
    public class Courses
    {
        [Key]
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        [Required(ErrorMessage = "Please select a Tuition")]
        public int? TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster Tuition { get; set; }
    }
}
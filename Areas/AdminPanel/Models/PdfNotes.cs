using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class PdfNotes
    {
        [Key]
        public int PdfNoteId { get; set; }

        [Required(ErrorMessage = "PDF Title is required")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? FilePath { get; set; }

        [NotMapped]
        public IFormFile? PdfFile { get; set; }

        [ForeignKey("CourseId")]
        public int CourseId { get; set; }

        [ValidateNever]
        public virtual CreateCourses? CreateCourses { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public int TuitionId { get; set; }
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active { get; set; } = 1;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
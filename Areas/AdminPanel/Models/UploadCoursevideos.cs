using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class UploadCoursevideos
    {
        [Key]
        public int courseVideoId { get; set; }


        [Required(ErrorMessage = "Video title is required")]
        [StringLength(150)]
        public string VideoTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Video URL is required")]
        [StringLength(500)]
        public string VideoUrl { get; set; } = string.Empty;

        public string? VideoDuration { get; set; }

        public int DisplayOrder { get; set; } = 1;

        public bool IsFreePreview { get; set; } = false;


        [ForeignKey("CourseId")]
        public int courseId { get; set; }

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
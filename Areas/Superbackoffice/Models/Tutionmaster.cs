using System;
using System.ComponentModel.DataAnnotations;

namespace ErpsoftwareTution.Areas.Superbackoffice.Models
{
    public class Tuitionmaster
    {
        [Key]
        public int TuitionId { get; set; }

        [Required(ErrorMessage = "Tuition Name is required")]
        [StringLength(150)]
        public string? TuitionName { get; set; }

        [Required(ErrorMessage = "Owner/Director Name is required")]
        [StringLength(100)]
        public string? OwnerName { get; set; }

        [Required(ErrorMessage = "Contact Number is required")]
        [Phone]
        [StringLength(15)]
        public string? ContactNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        // --- Naye Columns (Logo aur Website) ---
        [StringLength(255)]
        public string? Logo { get; set; } 

        [Url(ErrorMessage = "Please enter a valid website URL")]
        [StringLength(255)]
        public string? Website { get; set; }
        // ---------------------------------------

        [Required]
        public string? Address { get; set; }

        // --- Naye Columns (Location) ---
        [Display(Name = "City")]
        public string? City { get; set; }

        public int State { get; set; }

        public int Country { get; set; }
        // ---------------------------------------

        [StringLength(50)]
        public string? RegistrationNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        

    }
}
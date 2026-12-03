using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
// Dhyan dein: Agar Tuitionmaster kisi aur folder (jaise Superbackoffice) mein hai, toh uska namespace upar add karna padega.
// using ErpsoftwareTution.Models; ya using ErpsoftwareTution.Areas.Superbackoffice.Models;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class StudentRegistration
    {
        [Key]
        public int StudentId { get; set; }

        // --- Foreign Key Setup ---

        public int? classmasterid { get; set; }

        [ForeignKey("classmasterid")]
        public virtual ClassMaster? ClassMaster { get; set; }

        public int TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }


        [Required(ErrorMessage = "Student Name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; } // Male, Female, Other

        // --- Academic Information ---
        //  [Required(ErrorMessage = "Class/Standard is required")]
        // [Display(Name = "Class / Standard")]
        // public string? StandardOrClass { get; set; }

        [Display(Name = "School / College Name")]
        public string? SchoolName { get; set; }

        [Display(Name = "Education Board")]
        public string? Board { get; set; }

        // --- Contact & Login Information ---
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [Display(Name = "Student Phone")]
        public string? StudentPhone { get; set; }

        [Required(ErrorMessage = "Email is required for Login")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        // --- Parent/Guardian Information ---
        [Required(ErrorMessage = "Parent/Guardian Name is required")]
        [Display(Name = "Parent/Guardian Name")]
        public string? ParentName { get; set; }

        [Required(ErrorMessage = "Parent/Guardian Phone is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [Display(Name = "Parent Phone")]
        public string? ParentPhone { get; set; }

        // --- System Information ---
        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        [Display(Name = "Profile Photo")]
        public string? ProfileImagePath { get; set; }
    }
}
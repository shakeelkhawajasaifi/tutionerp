using ErpsoftwareTution.Areas.Superbackoffice.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Teachermaster
    {
        [Key]
        public int TeacherId { get; set; }

        // ==========================================
        // 1. BASIC DETAILS
        // ==========================================
        public string? Title { get; set; } // Mr, Mrs, Miss, Dr.

        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        // Bahar ke deshon me Last Name zaroori nahi hota (kuch log ek hi naam rakhte hain) isliye '?' lagaya hai
        public string? LastName { get; set; }

        public string? FatherOrSpouseName { get; set; } // Internationally Guardian/Spouse naam zyada chalta hai

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } // Male, Female, Other

        public DateTime? DateOfBirth { get; set; }
        public string? ProfileImage { get; set; }
        public string? NameOnIdCard { get; set; }

        // ==========================================
        // 2. EMPLOYMENT DETAILS
        // ==========================================
        [Required]
        public string EmployeeCode { get; set; } // e.g., TCH001

        public string? EmployeeType { get; set; } // Full-Time, Part-Time, Contract
        public string? Department { get; set; }
        public string? Designation { get; set; }

        public DateTime? JoiningDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; } = 0;

        public string? RfidCardNo { get; set; }

        // ==========================================
        // 3. CONTACT & GLOBAL ADDRESS
        // ==========================================
        [Required(ErrorMessage = "Mobile Number is required")]
        public string MobileNumber { get; set; } // Global API ke liye country code (e.g. +91, +1) ke sath save karein
        public string? AlternateNumber { get; set; }
        public string? Email { get; set; }

        // Global Standard Address Format
        public string? AddressLine1 { get; set; } // House No, Street
        public string? AddressLine2 { get; set; } // Locality, Landmark
        public string? PostalCode { get; set; }   // PinCode (India) / ZipCode (US) / PostCode (UK)

        public int? CountryId { get; set; } // Master table se aayega
        public int? StateId { get; set; }   // Master table se aayega
        public string? CityName { get; set; } // Manual type karega user

        // ==========================================
        // 4. GLOBAL BANK & IDENTITY (Payroll)
        // ==========================================
        public string? NationalOrTaxId { get; set; } // PAN (India), SSN (US), NIN (UK), Emirates ID

        public string? BankName { get; set; }
        public string? AccountNo { get; set; }
        public string? BankHolderName { get; set; }

        public string? IfscOrSwiftCode { get; set; } // IFSC (India) or SWIFT/BIC (International)
        public string? IbanNumber { get; set; }      // Europe/Middle-East me payment ke liye zaroori

        // ==========================================
        // 5. FAMILY & NOMINEE
        // ==========================================
        public string? NomineeName { get; set; }
        public string? NomineeRelation { get; set; }

        // ==========================================
        // 6. LOGIN DETAILS
        // ==========================================
        public string? Username { get; set; }
        public string? Password { get; set; }
        public DateTime? LastLoginDate { get; set; }

        // ==========================================
        // 7. SYSTEM & TENANT FIELDS
        // ==========================================
        public string? Remarks { get; set; }

        public int Active { get; set; } = 1; // 1 = Active, 0 = Soft Delete
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Multi-tenant Security
        [Required]
        public int TuitionId { get; set; }

        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }
    }
}
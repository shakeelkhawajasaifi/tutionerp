
using ErpsoftwareTution.Areas.Superbackoffice.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Adminlogin
    {
        [Key]
        public int AdminId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? FullName { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Please select a Tuition")]
        public int TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Admintype { get; set; } = 0;

       
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;



    }
}

using System.ComponentModel.DataAnnotations;

namespace ErpsoftwareTution.Areas.Superbackoffice.Models
{
    public class SuperBackoffice
    {
        [Key]
        public int SuperBAckId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

       
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}

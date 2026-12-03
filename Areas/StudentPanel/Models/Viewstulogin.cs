using System.ComponentModel.DataAnnotations;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Viewstulogin
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

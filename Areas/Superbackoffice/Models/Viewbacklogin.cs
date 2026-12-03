using System.ComponentModel.DataAnnotations;

namespace ErpsoftwareTution.Areas.Superbackoffice.Models
{
    public class Viewbacklogin
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

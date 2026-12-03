using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class StateMaster
    {
        [Key]
        public int StateId { get; set; }

        [Required]
        public string? StateName { get; set; }

        public int CountryId { get; set; }

        [ForeignKey("CountryId")]
        public virtual CountryMaster? Country { get; set; }

        public int Active { get; set; } = 1;
    }
}
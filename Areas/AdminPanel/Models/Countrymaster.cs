using System.ComponentModel.DataAnnotations;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class CountryMaster
    {
        [Key]
        public int CountryId { get; set; }

        [Required]
        public string? CountryName { get; set; }

        public int Active { get; set; } = 1;
    }
}
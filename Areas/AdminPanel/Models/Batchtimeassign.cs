using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Batchtimeassign
    {
        [Key]
        public int BatchTimeid { get; set; }

        // BatchMaster ka Batchid (dropdown me naam se select hoga)
        public int? Batchid { get; set; }

        // Batch ka wall-clock time (us desh ke local time me), e.g. 09:00 - 10:30
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // Kis desh/timezone ka time hai, e.g. "India Standard Time" ya "Asia/Kolkata"
        [MaxLength(100)]
        public string? TimeZoneId { get; set; }

        public int TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active { get; set; } = 0;
    }
}
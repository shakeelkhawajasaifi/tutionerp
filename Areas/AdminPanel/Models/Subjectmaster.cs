using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Subjectmaster
    {
        [Key]
        public int subjectId { get; set; }

        public string? subjectName { get; set; }
        public string? subjectcode { get; set; }
        public int Active { get; set; } = 0;
        public int TuitionId { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }



    }
}

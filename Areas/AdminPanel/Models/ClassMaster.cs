using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class ClassMaster
    {
        [Key]
        public int classmasterid { get; set; }

        public string? classname { get; set; }

        public int classorder { get; set; }
        public int Active { get; set; } =0;

        public DateTime createdAt { get; set; } = DateTime.UtcNow;
        public int TuitionId { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }




    }
}

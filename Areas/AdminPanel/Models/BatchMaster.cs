using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class BatchMaster
    {
        [Key]
       public int Batchid { get; set; }
        public string? BatchName { get; set; }
        public int? TeacherId { get; set; }

        public int classmasterid { get; set; }

        [ValidateNever]
        [ForeignKey("classmasterid")]
        public virtual ClassMaster? ClassMaster { get; set; }

        public int TuitionId { get; set; }
        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active {  get; set; } =0;

    }
}

using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Subjectterachermapping
    {
        [Key]
        public int MappingId { get; set; }

        // Batch (class batch se hi nikal jati hai, isliye classmasterid alag se save nahi kiya)
        public int? Batchid { get; set; }

        // Is batch me ye subject kaun sa teacher padhayega
        public int? TeacherId { get; set; }

        public int? subjectId { get; set; }

        public int TuitionId { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active { get; set; } = 0;
    }
}
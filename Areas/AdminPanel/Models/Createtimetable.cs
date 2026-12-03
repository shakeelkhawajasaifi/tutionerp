using ErpsoftwareTution.Areas.Superbackoffice.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpsoftwareTution.Areas.AdminPanel.Models
{
    public class Createtimetable
    {
        [Key]
        public int TimetableId { get; set; }

        // Day name: Monday, Tuesday...
        public string Timetableday { get; set; } = string.Empty;

        // Class batch se hi nikal jati hai (SubjectTeacherMapping wala hi pattern)
        public int? Batchid { get; set; }

        public int TuitionId { get; set; }

        [ValidateNever]
        [ForeignKey("TuitionId")]
        public virtual Tuitionmaster? Tuition { get; set; }

        public int Active { get; set; } = 0;
    }
}
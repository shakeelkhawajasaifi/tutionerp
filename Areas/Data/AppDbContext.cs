using Microsoft.EntityFrameworkCore;
using ErpsoftwareTution.Areas.AdminPanel.Models;
using ErpsoftwareTution.Areas.StudentPanel.Models;
using System.Security.Cryptography.X509Certificates;
using ErpsoftwareTution.Areas.Superbackoffice.Models;

namespace ErpsoftwareTution.Areas.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
    }
             public DbSet<Adminlogin> Adminlogins { get; set; }
             public DbSet<StudentRegistration> StudentRegistrations { get; set; }
               public DbSet<Courses> Coursess { get; set; }
             public DbSet<Tuitionmaster> Tuitionmasters { get; set; }
            public DbSet<SuperBackoffice> SuperBackoffices { get; set; }
            public DbSet<ClassMaster> ClassMasters { get; set; }
            public DbSet<BatchMaster> BatchMasters { get; set; }
            public DbSet<Subjectmaster> Subjectmasters { get; set; }
        public DbSet<CountryMaster> CountryMasters { get; set; }
        public DbSet<StateMaster> StateMasters { get; set; }
        
        public DbSet<Teachermaster> Teachermasters { get; set; }
        
        public DbSet<Batchtimeassign> Batchtimeassigns { get; set; }
        public DbSet<Subjectterachermapping> Subjectterachermappings { get; set; }
        
        public DbSet<Createtimetable> Createtimetables { get; set; }
        public DbSet<CreateCourses> CreateCoursess { get; set; }
        public DbSet<UploadCoursevideos> UploadCoursevideoss { get; set; }
        public DbSet<PdfNotes> PdfNotess { get; set; }
        public DbSet<StudentEnrollment> StudentEnrollments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<BatchMaster>()
                .HasOne(b => b.Tuition)
                .WithMany()
                .HasForeignKey(b => b.TuitionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentEnrollment>()
      .HasOne(e => e.Student)
      .WithMany()
      .HasForeignKey(e => e.StudentId)
      .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentEnrollment>()
                .HasOne(e => e.Batch)
                .WithMany()
                .HasForeignKey(e => e.BatchId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentEnrollment>()
                .HasOne(e => e.Tuition)
                .WithMany()
                .HasForeignKey(e => e.TuitionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentEnrollment>()
                .Property(e => e.TotalFees)
                .HasPrecision(18, 2);


        }

    }

}

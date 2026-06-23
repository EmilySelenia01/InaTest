using institutoApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace institutoApp.Data
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) {
        }//end CONSTRUCTOR

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enrollment>()
                .HasOne(m => m.Student)
                .WithMany(e => e.Enrollments)
                .HasForeignKey(m => m.IdStudent);

            modelBuilder.Entity<Enrollment>()
                .HasOne(c => c.Course)
                .WithMany(cd => cd.Enrollments)
                .HasForeignKey(c => c.IdCourse);

        }//end METHOD 


    }//end CLASS

}//end NAMESPACE


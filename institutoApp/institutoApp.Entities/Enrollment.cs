using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.Entities
{
    [Table("tbEnrollment")]
    public class Enrollment {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required.")]
        public int IdStudent { get; set; }

        [Required(ErrorMessage = "Course is required.")]
        public int IdCourse { get; set; }

        [Required(ErrorMessage = "Enrollment date is required.")]
        public DateTime EnrollmentDate { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public bool Status { get; set; } = true;

        [Required(ErrorMessage = "Creation date is required.")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //relationships with Student and Course
        public Student Student { get; set; }

        public Course Course { get; set; }


    }//end CLASS

}//end NAMESPACE

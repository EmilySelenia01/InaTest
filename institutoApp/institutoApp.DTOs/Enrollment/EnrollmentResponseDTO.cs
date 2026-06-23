using institutoApp.DTOs.Course;
using institutoApp.DTOs.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.DTOs.Enrollment
{
    public class EnrollmentResponseDTO {

        public int Id { get; set; }
        public StudentResponseDTO Student { get; set; }
        public CourseResponseeDTO Course { get; set; }

    }//end CLASS

}//end NAMESPACE

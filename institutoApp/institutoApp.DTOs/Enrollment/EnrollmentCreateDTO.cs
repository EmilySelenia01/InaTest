using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.DTOs.Enrollment
{
    public class EnrollmentCreateDTO {

        [Required(ErrorMessage = "Student is required.")]
        public int IdStudent { get; set; }

        [Required(ErrorMessage = "Course is required.")]
        public int IdCourse { get; set; }

    }//end CLASS

}//end NAMESPACE

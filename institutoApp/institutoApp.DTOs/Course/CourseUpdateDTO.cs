using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.DTOs.Course
{
    public class CourseUpdateDTO {

        [Required(ErrorMessage = "Id of course is required.")]
        public int IdCourse { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maximum capacity is required.")]
        public int MaximumCapacity { get; set; }


    }//end CLASS

}//end NAMESPACE

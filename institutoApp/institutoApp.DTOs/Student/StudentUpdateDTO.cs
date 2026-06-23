using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.DTOs.Student
{
    public class StudentUpdateDTO {

        [Required(ErrorMessage = "Id of student is required.")]
        public int IdStudent { get; set; }

        [Required(ErrorMessage = "Identification is required.")]
        public string Identification { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First last name is required.")]
        public string FirsttLastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Second last name is required.")]
        public string SecondLastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        public string PhoneNumber { get; set; } = string.Empty;


    }// end CLASS

}//end NAMESPACE

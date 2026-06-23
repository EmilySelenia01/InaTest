using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace institutoApp.DTOs.Student
{
    public class StudentResponseDTO {
        
        public int IdStudent { get; set; }
        public string Identification { get; set; }
        public string FirstName { get; set; }
        public string FirsttLastName { get; set; } 
        public string SecondLastName { get; set; } 
        public string Email { get; set; }
        public string PhoneNumber { get; set; } 


    }//end CLASS

}//end NAMESPACE

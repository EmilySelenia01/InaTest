using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Xml.Linq;

namespace institutoApp.Entities
{
    [Table("tbStudent")]
    [Index(nameof(Identification), nameof(Email), IsUnique = true)]
    public class Student {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdStudent { get; set; }

        [Required(ErrorMessage = "Identification is required.")]
        [MaxLength(20, ErrorMessage = "Identification cannot exceed 20 characters.")]
        public string Identification { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(100, ErrorMessage = "First name cannot exceed 100 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "First last name is required.")]
        [MaxLength(100, ErrorMessage = "First last name cannot exceed 100 characters.")]
        public string FirsttLastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Second last name is required.")]
        [MaxLength(100, ErrorMessage = "Second last name cannot exceed 100 characters.")]
        public string SecondLastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        public bool Status { get; set; } = true;

        [Required(ErrorMessage = "Creation date is required.")]
        public DateTime CreationDate { get; set; } = DateTime.Now;

        //relationships with Enrollment
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }//end CLASS

}//end NAMESPACE


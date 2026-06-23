using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace institutoApp.Entities
{
    [Table("tbCourse")]
    [Index(nameof(Name), IsUnique = true)]
    public class Course {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCourse { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maximum capacity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Maximum capacity must be greater than zero.")]
        public int MaximumCapacity { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public bool Status { get; set; } = true;

        [Required(ErrorMessage = "Creation date is required.")]
        public DateTime CreationDate { get; set; } = DateTime.Now;

        //relationships with Enrollment
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }//end CLASS

}//end NAMESPACE


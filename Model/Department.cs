using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Department
    {
        /*ID INT PK.
        • Name NVARCHAR(100) NOT NULL UNIQUE.
        • Ins_ID INT FK NULL → references Instructor(ID) (department head).
        • HiringDate DATE NOT NULL CHECK (HiringDate <= GETDATE()).*/

        public int Id { get; set; }


        [MaxLength(100, ErrorMessage = "Department Name must be less than 100 char")]
        public string? Name { get; set; }

        public int? Ins_ID { get; set; } // Foreign Key
        // Navigation property
      //  public Instructor? Instructor { get; set; }

        [Required]// Ensures that the property is not null
        [DataType(DataType.Date)]// to show only date part in views
        public DateTime HiringDate { get; set; }

    }
}

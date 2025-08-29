using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Instructor
    {
        /*
         • ID INT PK.
        • Name NVARCHAR(100) NOT NULL.
        • Salary DECIMAL(10,2) NOT NULL CHECK (Salary > 0).
        • Address NVARCHAR(150) NULL.
        • HourRateBouns DECIMAL(10,2) DEFAULT 0 CHECK (HourRateBouns >= 0).
        • Dept_ID INT FK NOT NULL → references Department(ID).*/

        public int Id { get; set; } // Primary Key


        [Required] // Ensures that the property is not null
        [MaxLength(100,ErrorMessage =" Instructor Name must be less than 100 char")]
        public string Name { get; set; } // Not Null, MaxLength can be added if needed


        [Required] // Ensures that the property is not null
        [Range(0.01, double.MaxValue)] // Salary must be greater than 0
        [Precision(10,2)] // يماثل DECIMAL(10,2)
        public decimal Salary { get; set; } // Not Null, Check constraint to be added in DB context configuration

        [MaxLength(150)]
        public string Address { get; set; } // Nullable, MaxLength can be added if needed

        [Range(0, double.MaxValue)] // HourRateBouns must be >= 0 
        [Precision(10,2)] // يماثل DECIMAL(10,2)
        public decimal HourRateBouns { get; set; } = 0; // Default value is 0, Check constraint to be added in DB context configuration

        //foreign key
        [Required]
        public int? Dept_ID { get; set; } // Foreign Key to Department(ID)
        //navigation property
      //  public Department? Department { get; set; }
    }
}

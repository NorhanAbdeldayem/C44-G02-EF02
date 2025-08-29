using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Student
    {
        /*ID INT PK (Primary Key).
        • FName NVARCHAR(50) NOT NULL.
        • LName NVARCHAR(50) NOT NULL.
        • Address NVARCHAR(150) NULL.
        • Age INT NOT NULL CHECK (Age BETWEEN 18 AND 60).
        • Dep_Id INT FK NOT NULL → references Department(ID).*/


        public int ID { get; set; }

        
        [MaxLength(50, ErrorMessage = "Your Name Must be less than 50 char")]
        public string? FName { get; set; }


        [MaxLength(50, ErrorMessage = "Your Name Must be less than 50 char")]
        public string? LName { get; set; }


        [MaxLength(150)]
        public string Address { get; set; }


        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        public int Dep_Id { get; set; }// Foreign Key
         // Navigation property
      //  public Department? Department { get; set; }
    }
}

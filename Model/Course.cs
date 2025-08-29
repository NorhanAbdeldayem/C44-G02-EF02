using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Course
    {
        /*• ID INT PK.
        • Duration INT NOT NULL CHECK (Duration > 0).
        • Name NVARCHAR(100) NOT NULL UNIQUE.
        • Description NVARCHAR(255) NULL.
        • Top_ID INT FK NOT NULL → references Topic(ID).*/

        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue)]// Duration must be greater than 0
        public int Duration { get; set; } // in hours

        [Required]
        [MaxLength(100, ErrorMessage = "Course Name must be less than 100 char")]
        public string Name { get; set; }

        [MaxLength(255, ErrorMessage = "Description must be less than 255 char")]
        public string? Description { get; set; }


        //foreign key
        [Required]
        public int Top_ID { get; set; }
        //navigation property
        //public Topic? Topic { get; set; }
    }
}

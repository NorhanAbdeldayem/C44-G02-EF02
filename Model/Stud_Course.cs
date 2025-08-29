using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Stud_Course
    {
        /*
         • Composite PK: (stud_ID, Course_ID).
        • stud_ID INT FK NOT NULL → references Student(ID).
        • Course_ID INT FK NOT NULL → references Course(ID).
        • Grade INT CHECK (Grade BETWEEN 0 AND 100).*/

        public int ID { get; set; }
        public int stud_ID { get; set; } // Foreign Key to Student(ID)
        public int Course_ID { get; set; } // Foreign Key to Course(ID)

        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        public int? Grade { get; set; } // Nullable, Check constraint to be added in DB context configuration

    }
}

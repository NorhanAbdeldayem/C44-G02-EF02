using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Course_Inst
    {
        /*
         • Composite PK: (inst_ID, Course_ID).
        • inst_ID INT FK NOT NULL → references Instructor(ID).
        • Course_ID INT FK NOT NULL → references Course(ID).
        • evaluate INT NULL CHECK (evaluate BETWEEN 1 AND 10).*/

        public int ID { get; set; }
        public int inst_ID { get; set; } // Foreign Key to Instructor(ID)
        public int Course_ID { get; set; } // Foreign Key to Course(ID)

        [Range(1, 10, ErrorMessage = "evaluate must be between 1 and 10")]
        public int? evaluate { get; set; } // Nullable, Check constraint to be added in DB context configuration
    }
}

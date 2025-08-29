using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.Model
{
    public class Topic
    {
        /*
         • ID INT PK.
         • Name NVARCHAR(100) NOT NULL UNIQUE.*/

        public int Id { get; set; } // Primary Key

        [Required]
        [MaxLength(100, ErrorMessage = "Topic Name must be less than 100 char")]
        public string Name { get; set; }
    }
}

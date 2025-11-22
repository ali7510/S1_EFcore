using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    internal class Instructor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Address { get; set; }

        [Column(TypeName ="Money")]
        public int Bonus { get; set; }
        [Required]
        [Column(TypeName = "Money")]
        public int Salary { get; set; }

        public int Hour_Rate { get; set; }
    }
}

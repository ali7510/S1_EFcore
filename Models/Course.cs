using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    internal class Course
    {
        [Key]
        public int Id { get; set; }
        [Column("CrsName")]
        public string? Name { get; set; }

        public int Duration { get; set; }
        public string? Description { get; set; }
    }
}

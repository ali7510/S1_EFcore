using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Address { get; set; }
        [Required]

        public string? Gender { get; set; }
        [Required]

        public string? Position { get; set; }
        public int BD_Year { get; set; }
        [Range(1,12)]
        public int BD_Month { get; set; }
        [Range(1, 30)]
        public int BD_Day { get; set; }

    }
}

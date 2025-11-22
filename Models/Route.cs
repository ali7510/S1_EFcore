using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    internal class Route
    {
        public int Id { get; set; }
        [Column(TypeName ="decimal(18,2)")]
        public double Distance { get; set; }
        [Required]
        public string? Origin { get; set; }
        [Required]
        public string? Classification { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Description { get; set; }
        public int Amount { get; set; }
        [Column("Date", TypeName ="datetime")]
        public DateTime Date { get; set; }
    }
}

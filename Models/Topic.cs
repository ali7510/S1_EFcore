using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    internal class Topic
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}

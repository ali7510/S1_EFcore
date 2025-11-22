using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    [PrimaryKey("Emp_Id", "Qualifications")]
    internal class Emp_Qualification
    {
        public int Emp_Id { get; set; }
        public string? Qualifications { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.Models
{
    [PrimaryKey("AL_Id", "Phones")]
    internal class Airline_Phone
    {
        public int AL_Id { get; set; }
        public string? Phones { get; set; }
    }
}

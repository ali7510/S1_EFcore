using Microsoft.EntityFrameworkCore;
using S1_EFcore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1_EFcore.DatabaseContext
{
    internal class AirlineContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-O072EL3\\SQLEXPRESS;Database=Airline_DB;Trusted_Connection=true;TrustServerCertificate=true");
        }

        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Airline_Phone> AirlinePhones { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Emp_Qualification> Emp_Qualifications { get; set; }

    }
}

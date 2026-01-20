using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _236EF.Models
{
    public class App236Context : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=NEXTOUCH313\SQLEXPRESS;Database=VGPEC;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public App236Context()
        {
           Database.EnsureCreated();
        }
    }
}

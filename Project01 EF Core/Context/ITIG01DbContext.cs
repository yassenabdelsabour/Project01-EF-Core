using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Project01_EF_Core.Context
{
     
    internal class ITIG01DbContext:DbContext
    {
        public ITIG01DbContext(): base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-T8S46TQ;Database=ITIG01Db;Trusted_Connection=True;TrustServerCertificate = true ");
        }
        public DbSet<Models.Instructors> Instructors { get; set; }
        public DbSet<Models.Departments> Departments { get; set; }
        public DbSet<Models.Topics> Topics { get; set; }
        public DbSet<Models.Course_Insts> Course_Insts { get; set; }
        public DbSet<Models.Courses> Courses { get; set; }
        public DbSet<Models.Student> Students { get; set; }

    }
}

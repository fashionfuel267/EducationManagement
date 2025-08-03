using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationManagement_DLL.Models
{
  public class SchoolContext: IdentityDbContext<ApplicationUser>
    {
        public SchoolContext()
        {
        }

        public SchoolContext(DbContextOptions<SchoolContext> options)
            : base(options)
        {
        }
        public DbSet<School> Schools { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
 
                optionsBuilder.UseSqlServer("Data Source= DESKTOP-QM0E3TS\\SQLEXPRESS  ;Initial Catalog=dbEdum;user id=sa;password=123;TrustServerCertificate=true; ");
              
            }
        }
    }
    public class ApplicationUser : IdentityUser
    {
    }

}

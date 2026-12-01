using Termini.Data.Modeli;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection.Emit;

namespace Termini.Servisi
{
    public class TerminiDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(ConfigurationManager.ConnectionStrings["Termini"].ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
        
       
        public DbSet<Termin> Termini { get; set; }
      
    }
}

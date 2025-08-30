using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leccion_Acosta.CONTEXT
{
    public class VeterinariaDbContext : DbContext
    {
        public DbSet<clases.Veterinaria> Veterinarias => Set<clases.Veterinaria>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=PC5_LAB1\\SQLEXPRESS;Database=leccion;Trusted_Connection=True;TrustServerCertificate=true;");
        }
    }
}

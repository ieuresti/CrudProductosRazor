using CrudProductosRazor.Modelos;
using Microsoft.EntityFrameworkCore;

namespace CrudProductosRazor.Datos
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        // Modelos
        public DbSet<Producto> Productos { get; set; }
    }
}

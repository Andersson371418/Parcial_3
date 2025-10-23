using System.Data.Entity;
using ControlEventosMVC_2948012023.Models;

namespace ControlEventosMVC_2948012023.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
            Database.SetInitializer<ApplicationDbContext>(new CreateDatabaseIfNotExists<ApplicationDbContext>());
        }

        public DbSet<Evento> Eventos { get; set; }
    }
}

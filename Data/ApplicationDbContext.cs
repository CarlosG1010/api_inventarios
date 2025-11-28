using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Dispositivo> Dispositivos { get; set; }
        public DbSet<Marcas> Marcas { get; set; }
        public DbSet<IncidentType> IncidentTypes { get; set; }
        public DbSet<Incidents> Incidents { get; set; }
        public DbSet<Cargo> Cargos { get; set; }
        public DbSet<Asignacion> Asignaciones { get; set; }
        public DbSet<Actualizacion> Actualizacion { get; set; }

    }
}

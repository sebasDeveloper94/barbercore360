using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Infrastructure.Persistence
{
    public class BarberiaDbContext : DbContext
    {
        public BarberiaDbContext(DbContextOptions<BarberiaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Insumo> Insumos => Set<Insumo>();
        public DbSet<Cita> Citas => Set<Cita>();
        public DbSet<MovimientoFinanciero> MovimientosFinancieros => Set<MovimientoFinanciero>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(BarberiaDbContext).Assembly);
        }
    }
}

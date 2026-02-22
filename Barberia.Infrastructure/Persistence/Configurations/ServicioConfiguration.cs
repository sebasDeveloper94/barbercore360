using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barberia.Infrastructure.Persistence.Configurations
{
    public class ServicioConfiguration : IEntityTypeConfiguration<Servicio>
    {
        public void Configure(EntityTypeBuilder<Servicio> builder)
        {
            builder.ToTable("Servicios");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(x => x.Nombre);

            builder.Property(x => x.PrecioBase)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.Property(x => x.DuracionMinutos)
                .IsRequired();

            builder.Property(x => x.Activo)
                .IsRequired();
        }
    }
}

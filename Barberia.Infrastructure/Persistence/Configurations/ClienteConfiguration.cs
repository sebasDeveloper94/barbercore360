using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barberia.Infrastructure.Persistence.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Telefono)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(x => x.Telefono);

            builder.Property(x => x.Email)
                .HasMaxLength(200);

            builder.Property(x => x.FechaRegistro)
                .IsRequired();

            builder.Property(x => x.Observaciones)
                .HasMaxLength(500);
        }
    }
}

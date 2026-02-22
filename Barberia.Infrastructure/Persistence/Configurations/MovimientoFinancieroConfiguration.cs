using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Infrastructure.Persistence.Configurations
{
    public class MovimientoFinancieroConfiguration
        : IEntityTypeConfiguration<MovimientoFinanciero>
    {
        public void Configure(EntityTypeBuilder<MovimientoFinanciero> builder)
        {
            builder.ToTable("MovimientosFinancieros");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Tipo)
                .IsRequired();

            builder.Property(x => x.Monto)
                .IsRequired()
                .HasColumnType("decimal(12,2)");

            builder.Property(x => x.Fecha)
                .IsRequired();

            builder.Property(x => x.Descripcion)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasIndex(x => x.Fecha);
            builder.HasIndex(x => x.Tipo);

            builder.HasOne<Cita>()
                .WithMany()
                .HasForeignKey(x => x.CitaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

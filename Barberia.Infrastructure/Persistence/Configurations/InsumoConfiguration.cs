using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Infrastructure.Persistence.Configurations
{
    public class InsumoConfiguration : IEntityTypeConfiguration<Insumo>
    {
        public void Configure(EntityTypeBuilder<Insumo> builder)
        {
            builder.ToTable("Insumos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(x => x.Nombre);

            builder.Property(x => x.CostoUnitario)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.Property(x => x.StockActual)
                .IsRequired();

            builder.Property(x => x.Activo)
                .IsRequired();
        }
    }
}

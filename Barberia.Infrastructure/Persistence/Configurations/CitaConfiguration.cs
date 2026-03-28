using Barberia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Infrastructure.Persistence.Configurations
{
    public class CitaConfiguration : IEntityTypeConfiguration<Cita>
    {
        public void Configure(EntityTypeBuilder<Cita> builder)
        {
            builder.ToTable("Citas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FechaHoraInicio)
                .IsRequired();

            builder.Property(x => x.FechaHoraFin)
                .IsRequired();

            builder.Property(x => x.Estado)
                .IsRequired();

            builder.Property(x => x.CanalOrigen)
                .IsRequired();

            builder.Property(x => x.Observaciones)
                .HasMaxLength(500);

            builder.HasIndex(x => x.UsuarioId);
            builder.HasIndex(x => x.ClienteId);
            builder.HasIndex(x => x.FechaHoraInicio);

            builder.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Servicio>()
                .WithMany()
                .HasForeignKey(x => x.ServicioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Cliente)
                                        .WithMany()
                                        .HasForeignKey(x => x.ClienteId)
                                        .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Servicio)
                .WithMany()
                .HasForeignKey(x => x.ServicioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

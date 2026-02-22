using Barberia.Domain.Enums;

namespace Barberia.Domain.Entities
{
    public class Cita
    {
        public Guid Id { get; private set; }

        public Guid ClienteId { get; private set; }

        public Guid ServicioId { get; private set; }

        public Guid UsuarioId { get; private set; }

        public DateTime FechaHoraInicio { get; private set; }

        public DateTime FechaHoraFin { get; private set; }

        public EstadoCita Estado { get; private set; }

        public CanalOrigenCita CanalOrigen { get; private set; }

        public string? Observaciones { get; private set; }

        private Cita() { }

        public Cita(
            Guid clienteId,
            Guid servicioId,
            Guid usuarioId,
            DateTime fechaHoraInicio,
            int duracionServicioMinutos,
            CanalOrigenCita canalOrigen)
        {
            if (duracionServicioMinutos <= 0)
                throw new ArgumentException("Duración inválida");

            Id = Guid.NewGuid();
            ClienteId = clienteId;
            ServicioId = servicioId;
            UsuarioId = usuarioId;
            FechaHoraInicio = fechaHoraInicio;
            FechaHoraFin = fechaHoraInicio.AddMinutes(duracionServicioMinutos);
            Estado = EstadoCita.Agendada;
            CanalOrigen = canalOrigen;
        }

        public void Cancelar(string? motivo)
        {
            if (Estado == EstadoCita.Finalizada)
                throw new InvalidOperationException("No se puede cancelar una cita finalizada");

            Estado = EstadoCita.Cancelada;
            Observaciones = motivo;
        }

        public void Finalizar()
        {
            if (Estado != EstadoCita.Agendada)
                throw new InvalidOperationException("Solo citas agendadas pueden finalizarse");

            Estado = EstadoCita.Finalizada;
        }
    }
}

using Barberia.Domain.Enums;

namespace Barberia.Domain.Entities
{
    public class Cita
    {
        public Guid Id { get; private set; }

        public Guid ClienteId { get; private set; }
        public Cliente Cliente { get; private set; }

        public Guid ServicioId { get; private set; }
        public Servicio Servicio { get; private set; }

        public Guid UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; }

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
            DateTime fechaHoraFin,
            CanalOrigenCita canalOrigen,
            string? observaciones)
        {
            Id = Guid.NewGuid();
            ClienteId = clienteId;
            ServicioId = servicioId;
            UsuarioId = usuarioId;
            FechaHoraInicio = fechaHoraInicio;
            FechaHoraFin = fechaHoraFin;
            Estado = EstadoCita.Agendada;
            CanalOrigen = canalOrigen;
            Observaciones = observaciones;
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

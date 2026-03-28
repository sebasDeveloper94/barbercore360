using Barberia.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Application.Features.Citas.ListarCitas
{
    public class ListarCitasService
    {
        private readonly ICitaConsultaRepository _repository;

        public ListarCitasService(ICitaConsultaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ListarCitasResponse>> Ejecutar()
        {
            var data = await _repository.ObtenerListado();

            return data.Select(x => new ListarCitasResponse
            {
                Id = x.Id,
                Cliente = x.Cliente,
                Servicio = x.Servicio,
                Barbero = x.Barbero,
                Inicio = x.Inicio,
                Fin = x.Fin
            }).ToList();
        }
    }
}

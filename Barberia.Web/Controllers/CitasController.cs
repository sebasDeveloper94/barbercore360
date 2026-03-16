using Barberia.Application.Features.Citas.CrearCita;
using Microsoft.AspNetCore.Mvc;

namespace Barberia.Web.Controllers;

public class CitasController : Controller
{
    private readonly CrearCitaService _crearCitaService;

    public CitasController(CrearCitaService crearCitaService)
    {
        _crearCitaService = crearCitaService;
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearCitaRequest request)
    {
        var result = await _crearCitaService.Ejecutar(request);

        if (!result.Exito)
        {
            ViewBag.Error = result.Mensaje;
            return View();
        }

        return RedirectToAction("Detalle", new { id = result.CitaId });
    }

    public IActionResult Detalle(Guid id)
    {
        ViewBag.CitaId = id;
        return View();
    }
}
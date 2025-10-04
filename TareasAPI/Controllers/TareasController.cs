using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasAPI.Models;

namespace TareasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        private readonly Bdtareas903Context _baseDatos;

        public TareasController(Bdtareas903Context baseDatos)
        {
            _baseDatos = baseDatos;
        }

        // Método GET ListaTareas
        [HttpGet]
        [Route("ListaTareas")]
        public async Task<IActionResult> Lista()
        {
            var listaTareas = await _baseDatos.Tareas.ToListAsync();
            return Ok(listaTareas);
        }

        [HttpPost]
        [Route("AgregarTarea")]
        public async Task<IActionResult> Agregar([FromBody] TareaRequest request)
        {
            try
            {
                // Validar que la fecha esté presente
                if (string.IsNullOrEmpty(request.Fecha))
                {
                    return BadRequest("La fecha es requerida");
                }

                // Convertir string a DateOnly
                if (!DateOnly.TryParse(request.Fecha, out DateOnly fecha))
                {
                    return BadRequest("Formato de fecha inválido. Use formato YYYY-MM-DD");
                }

                var tarea = new Tarea
                {
                    Nombre = request.Nombre,
                    Fecha = fecha,
                    Materia = request.Materia
                };

                await _baseDatos.Tareas.AddAsync(tarea);
                await _baseDatos.SaveChangesAsync();
                return Ok(tarea);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al agregar tarea: {ex.Message}");
            }
        }

        [HttpPut]
        [Route("ModificarTarea/{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] TareaRequest request)
        {
            try
            {
                var tareaModificar = await _baseDatos.Tareas.FindAsync(id);

                if (tareaModificar == null)
                {
                    return BadRequest("No existe la tarea");
                }

                tareaModificar.Nombre = request.Nombre;
                tareaModificar.Materia = request.Materia;

                // Actualizar la fecha si se proporciona
                if (!string.IsNullOrEmpty(request.Fecha))
                {
                    if (!DateOnly.TryParse(request.Fecha, out DateOnly fecha))
                    {
                        return BadRequest("Formato de fecha inválido. Use formato YYYY-MM-DD");
                    }
                    tareaModificar.Fecha = fecha;
                }

                await _baseDatos.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al modificar tarea: {ex.Message}");
            }
        }

        // Método Delete EliminarTareas
        [HttpDelete]
        [Route("EliminarTarea/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var tareaEliminar = await _baseDatos.Tareas.FindAsync(id);

                if (tareaEliminar == null)
                {
                    return BadRequest("No se encontró la tarea");
                }

                _baseDatos.Tareas.Remove(tareaEliminar);
                await _baseDatos.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar tarea: {ex.Message}");
            }
        }

        // Clase auxiliar para recibir datos
        public class TareaRequest
        {
            public string? Nombre { get; set; }
            public string? Fecha { get; set; }
            public string Materia { get; set; } = string.Empty;
        }
    }
}
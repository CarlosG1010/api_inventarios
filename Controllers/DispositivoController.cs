using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DispositivoController : ControllerBase
    {
        private readonly IDispositivoService _dispositivoService;

        public DispositivoController(IDispositivoService dispositivoService)
        {
            _dispositivoService = dispositivoService;
        }

        // GET: api/dispositivo/list
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<Dispositivo>>> ListAll()
        {
            try
            {
                var dispositivos = await _dispositivoService.GetAllDispositivosAsync();
                return Ok(dispositivos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // POST: api/dispositivo/insert
        [HttpPost("insert")]
        public async Task<ActionResult> Insert([FromBody] Dispositivo dispositivo)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                    .ToList();

                return BadRequest(new { errores });
            }

            try
            {
                await _dispositivoService.InsertDispositivoAsync(dispositivo);
                return Created("", new { mensaje = "Dispositivo registrado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "No se ha podido registrar en la base de datos",
                    error = ex.Message
                });
            }
        }

        // GET: api/dispositivo/search/5
        [HttpGet("search/{id}")]
        public async Task<ActionResult<Dispositivo>> Buscar(long id)
        {
            try
            {
                var dispositivo = await _dispositivoService.GetDispositivoByIdAsync(id);
                if (dispositivo == null)
                {
                    return NotFound(new { error = $"No se encuentra dispositivo con el ID: {id}" });
                }

                return Ok(dispositivo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/dispositivo/update/5
        [HttpPut("update/{id}")]
        public async Task<ActionResult> Update(long id, [FromBody] Dispositivo newDispositivo)
        {
            try
            {
                var updatedDispositivo = await _dispositivoService.UpdateDispositivoAsync(id, newDispositivo);
                return Ok(new { mensaje = "Dispositivo actualizado correctamente" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/dispositivo/5/estado?nuevoEstado=0
        [HttpPut("{id}/estado")]
        public async Task<ActionResult<Dispositivo>> CambiarEstadoDispositivo(long id, [FromQuery] int nuevoEstado)
        {
            try
            {
                var dispositivoActualizado = await _dispositivoService.CambiarEstadoDispositivoAsync(id, nuevoEstado);
                return Ok(dispositivoActualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
            }
        }
    }
}

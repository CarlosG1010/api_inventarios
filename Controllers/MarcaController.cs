using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaService _marcasService;

        public MarcaController(IMarcaService marcasService)
        {
            _marcasService = marcasService;
        }

        // GET: api/marcas/listall
        [HttpGet("listall")]
        public async Task<ActionResult<IEnumerable<Marcas>>> ListAll()
        {
            try
            {
                var marcas = await _marcasService.FindAllAsync();
                return Ok(marcas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", error = ex.Message });
            }
        }

        // POST: api/marcas/insert
        [HttpPost("insert")]
        public async Task<ActionResult> Insert([FromBody] Marcas marcas)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        field = x.Key,
                        errors = x.Value.Errors.Select(e => e.ErrorMessage)
                    })
                    .ToList();

                return BadRequest(new { errores });
            }

            try
            {
                await _marcasService.InsertAsync(marcas);
                return CreatedAtAction(nameof(Buscar), new { id = marcas.Id },
                    new { mensaje = "Marca registrada exitosamente" });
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

        // GET: api/marcas/search/{id}
        [HttpGet("search/{id}")]
        public async Task<ActionResult<Marcas>> Buscar(long id)
        {
            try
            {
                var marca = await _marcasService.FindByIdAsync(id);
                if (marca != null)
                {
                    return Ok(marca);
                }
                else
                {
                    return NotFound(new { error = $"No se encuentra marca con el ID: {id}" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", error = ex.Message });
            }
        }

        // PUT: api/marcas/update/{id}
        [HttpPut("update/{id}")]
        public async Task<ActionResult> Update(long id, [FromBody] Marcas newMarcas)
        {
            try
            {
                var marca = await _marcasService.FindByIdAsync(id);
                if (marca != null)
                {
                    marca.NameMarca = newMarcas.NameMarca;
                    marca.Estado = newMarcas.Estado;
                    await _marcasService.UpdateAsync(marca);
                    return Ok(new { mensaje = "Marca actualizada correctamente" });
                }
                else
                {
                    return NotFound(new { error = $"No se encuentra marca con el ID: {id}" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", error = ex.Message });
            }
        }

        // PUT: api/marcas/{id}/estado?nuevoEstado=0
        [HttpPut("{id}/estado")]
        public async Task<ActionResult<Marcas>> CambiarEstadoMarca(long id, [FromQuery] int nuevoEstado)
        {
            try
            {
                var marcaActualizada = await _marcasService.CambiarEstadoAsync(id, nuevoEstado);
                return Ok(marcaActualizada);
            }
            catch (Exception ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
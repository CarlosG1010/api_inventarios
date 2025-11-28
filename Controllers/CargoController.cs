using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;


namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CargoController : ControllerBase
    {
        private readonly ICargoService _cargoService;

        public CargoController(ICargoService cargoService)
        {
            _cargoService = cargoService;
        }

        // GET: api/cargo/listall
        [HttpGet("listall")]
        public async Task<ActionResult<IEnumerable<Cargo>>> ListAll()
        {
            try
            {
                var listAll = await _cargoService.FindAllAsync();
                return Ok(listAll);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", error = ex.Message });
            }
        }

        // POST: api/cargo/insert
        [HttpPost("insert")]
        public async Task<ActionResult<object>> Insert([FromBody] Cargo cargo)
        {
            var response = new Dictionary<string, object>();

            // Validar modelo
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors)
                    .Select(x => x.ErrorMessage)
                    .ToList();
                response["errores"] = errores;
                return BadRequest(response);
            }

            try
            {
                await _cargoService.InsertAsync(cargo);
                response["mensaje"] = "Cargo registrado exitosamente";
                return CreatedAtAction(nameof(ListAll), response);
            }
            catch (Exception ex)
            {
                response["mensaje"] = "No se ha podido registrar en la base de datos";
                response["error"] = ex.Message;
                return StatusCode(500, response);
            }
        }

        // PUT: api/cargo/update/5
        [HttpPut("update/{id}")]
        public async Task<ActionResult<object>> Update(long id, [FromBody] Cargo newCargo)
        {
            var response = new Dictionary<string, object>();
            try
            {
                var cargo = await _cargoService.FindByIdAsync(id);
                if (cargo == null)
                {
                    response["error"] = $"No se encuentra cargo con el ID: {id}";
                    return NotFound(response);
                }

                cargo.name_cargo = newCargo.name_cargo;
                cargo.Estado = newCargo.Estado;
                await _cargoService.UpdateAsync(cargo);

                response["Mensaje"] = "Cargo actualizado correctamente";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response["mensaje"] = "Error al actualizar el cargo";
                response["error"] = ex.Message;
                return StatusCode(500, response);
            }
        }

        // GET: api/cargo/autocomplete?search=contador
        [HttpGet("autocomplete")]
        public async Task<ActionResult<List<Cargo>>> Autocomplete([FromQuery] string? search)
        {
            try
            {
                Console.WriteLine($"Parámetro recibido: '{search}'"); // DEBUG

                if (string.IsNullOrWhiteSpace(search))
                {
                    return BadRequest(new
                    {
                        mensaje = "El parámetro 'search' es requerido y no puede estar vacío"
                    });
                }

                var results = await _cargoService.AutocompleteCargoNameAsync(search);
                Console.WriteLine($"Resultados encontrados: {results.Count}"); // DEBUG
                return Ok(results);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}"); // DEBUG
                return StatusCode(500, new { mensaje = "Error en la búsqueda", error = ex.Message });
            }
        }

        // PUT: api/cargo/{id}/estado?nuevoEstado=0
        [HttpPut("{id}/estado")]
        public async Task<ActionResult<Cargo>> CambiarEstadoCargo(long id, [FromQuery] int nuevoEstado)
        {
            try
            {
                var cargoActualizado = await _cargoService.CambiarEstadoAsync(id, nuevoEstado);
                return Ok(cargoActualizado);
            }
            catch (Exception ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentTypeController : ControllerBase
    {
        private readonly IIncident_typeService _incidentTypeService;

        public IncidentTypeController(IIncident_typeService incidentTypeService)
        {
            _incidentTypeService = incidentTypeService;
        }

        [HttpGet("listAll")]
        public async Task<ActionResult<IEnumerable<IncidentType>>> ListAll()
        {
            try
            {
                var incidentTypes = await _incidentTypeService.FindAllAsync();

                if (!incidentTypes.Any())
                {
                    return NoContent(); // 204 No Content
                }

                return Ok(incidentTypes); // 200 OK
            }
            catch (Exception ex)
            {
                // Log the exception here if you have a logging system
                return StatusCode(500, $"Error al obtener la lista de tipos de incidentes: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IncidentType>> GetById(long id)
        {
            try
            {
                var incidentType = await _incidentTypeService.FindByIdAsync(id);

                if (incidentType == null)
                {
                    return NotFound($"Tipo de incidente con ID {id} no encontrado.");
                }

                return Ok(incidentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener el tipo de incidente: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<IncidentType>> Create([FromBody] IncidentType incidentType)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdIncidentType = await _incidentTypeService.CreateAsync(incidentType);
                return CreatedAtAction(nameof(GetById), new { id = createdIncidentType.Id }, createdIncidentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al crear el tipo de incidente: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IncidentType>> Update(long id, [FromBody] IncidentType incidentType)
        {
            try
            {
                if (id != incidentType.Id)
                {
                    return BadRequest("El ID del parámetro no coincide con el ID del objeto.");
                }

                if (!await _incidentTypeService.ExistsAsync(id))
                {
                    return NotFound($"Tipo de incidente con ID {id} no encontrado.");
                }

                var updatedIncidentType = await _incidentTypeService.UpdateAsync(incidentType);
                return Ok(updatedIncidentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al actualizar el tipo de incidente: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(long id)
        {
            try
            {
                var deleted = await _incidentTypeService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound($"Tipo de incidente con ID {id} no encontrado.");
                }

                return NoContent(); // 204 No Content
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar el tipo de incidente: {ex.Message}");
            }
        }
    }
}
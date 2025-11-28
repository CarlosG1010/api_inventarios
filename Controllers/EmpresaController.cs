using ApiInfraestructura.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiInfraestructura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _service;

        public EmpresaController(IEmpresaService service)
        {
            _service = service;
        }

        [HttpGet("listAll")]
        public async Task<IActionResult> ListAll()
        {
            var empresas = await _service.FindAllAsync();
            return Ok(empresas);
        }

        [HttpGet("equipos-count")]
        public async Task<IActionResult> CountEquiposByEmpresa()
        {
            var result = await _service.CountEquiposByEmpresaAsync();
            return Ok(result);
        }


        [HttpPost("insert")]
        public async Task<IActionResult> Insert([FromBody] Empresa empresa)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nueva = await _service.InsertAsync(empresa);
            return CreatedAtAction(nameof(Buscar), new { id = nueva.Id }, nueva);
        }

        [HttpGet("search/{id}")]
        public async Task<IActionResult> Buscar(long id)
        {
            var empresa = await _service.FindByIdAsync(id);
            if (empresa == null)
                return NotFound(new { Error = $"No se encuentra empresa con el ID: {id}" });

            return Ok(empresa);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] Empresa newEmpresa)
        {
            var empresa = await _service.FindByIdAsync(id);
            if (empresa == null)
                return NotFound(new { Error = $"No se encuentra empresa con el ID: {id}" });

            empresa.NomEmpresa = newEmpresa.NomEmpresa;
            empresa.Direccion = newEmpresa.Direccion;
            empresa.StEmpresa = newEmpresa.StEmpresa;

            var updated = await _service.UpdateAsync(empresa);
            return Ok(new { Mensaje = "Empresa actualizada correctamente", Empresa = updated });
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(long id, [FromQuery] int nuevoEstado)
        {
            var empresa = await _service.CambiarEstadoAsync(id, nuevoEstado);
            if (empresa == null)
                return NotFound(new { Error = $"Empresa con ID {id} no encontrada" });

            return Ok(empresa);
        }
    }
}
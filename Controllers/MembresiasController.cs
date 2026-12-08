using ExaFinal_SandovalRamos.Entidades;
using ExaFinal_SandovalRamos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaFinal_SandovalRamos.Controllers
{
    [ApiController]
    [Route("api/membresias")]
    [Authorize(Roles = "ADMIN")]
    public class MembresiasController : ControllerBase
    {
        private readonly IRepository<Membresia> _membresiaRepo;

        public MembresiasController(IRepository<Membresia> membresiaRepo)
        {
            _membresiaRepo = membresiaRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Membresia>>> Get()
        {
            var membresias = await _membresiaRepo.GetAllAsync();
            return Ok(membresias);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Membresia>> Get(int id)
        {
            var membresia = await _membresiaRepo.GetByIdAsync(id);

            if (membresia == null)
            {
                return NotFound($"La membresía con ID {id} no existe.");
            }

            return Ok(membresia);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Membresia membresia)
        {
            await _membresiaRepo.AddAsync(membresia);
            await _membresiaRepo.SaveChangesAsync();

            return Ok("Membresía registrada correctamente.");
        }

        [HttpPut]
        public async Task<ActionResult> Put(Membresia membresia)
        {
            var datosMembresia = await _membresiaRepo.GetByIdAsync(membresia.MembresiaId);

            if (datosMembresia == null)
            {
                return BadRequest($"La membresía con ID {membresia.MembresiaId} no existe.");
            }

            datosMembresia.Nombre = membresia.Nombre;
            datosMembresia.Descripcion = membresia.Descripcion;
            datosMembresia.DuracionDias = membresia.DuracionDias;
            datosMembresia.Precio = membresia.Precio;
            datosMembresia.EsRenovable = membresia.EsRenovable;
            datosMembresia.IsActive = membresia.IsActive;

            await _membresiaRepo.UpdateAsync(datosMembresia);
            await _membresiaRepo.SaveChangesAsync();

            return Ok("Membresía actualizada correctamente.");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var membresia = await _membresiaRepo.GetByIdAsync(id);

            if (membresia == null)
            {
                return BadRequest($"La membresía con ID {id} no existe.");
            }

            await _membresiaRepo.DeleteAsync(membresia);
            await _membresiaRepo.SaveChangesAsync();

            return NoContent();
        }
    }
}
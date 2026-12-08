using ExaFinal_SandovalRamos.Entidades;
using ExaFinal_SandovalRamos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaFinal_SandovalRamos.Controllers
{
    [ApiController]
    [Route("api/entrenadores")]
    [Authorize(Roles = "ADMIN")]
    public class EntrenadoresController : ControllerBase
    {
        private readonly IRepository<Entrenadore> _entrenadorRepo;

        public EntrenadoresController(IRepository<Entrenadore> entrenadorRepo)
        {
            _entrenadorRepo = entrenadorRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entrenadore>>> Get()
        {
            var entrenadores = await _entrenadorRepo.GetAllAsync();
            return Ok(entrenadores);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Entrenadore>> Get(int id)
        {
            var entrenador = await _entrenadorRepo.GetByIdAsync(id);

            if (entrenador == null)
            {
                return NotFound($"El entrenador con ID {id} no existe.");
            }

            return Ok(entrenador);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Entrenadore entrenador)
        {
            await _entrenadorRepo.AddAsync(entrenador);
            await _entrenadorRepo.SaveChangesAsync();

            return Ok("Entrenador registrado correctamente.");
        }

        [HttpPut]
        public async Task<ActionResult> Put(Entrenadore entrenador)
        {
            var datosEntrenador = await _entrenadorRepo.GetByIdAsync(entrenador.EntrenadorId);

            if (datosEntrenador == null)
            {
                return BadRequest($"El entrenador con ID {entrenador.EntrenadorId} no existe.");
            }

            datosEntrenador.UserId = entrenador.UserId;
            datosEntrenador.Especialidad = entrenador.Especialidad;
            datosEntrenador.Certificaciones = entrenador.Certificaciones;
            datosEntrenador.FechaIngreso = entrenador.FechaIngreso;
            datosEntrenador.IsActive = entrenador.IsActive;

            await _entrenadorRepo.UpdateAsync(datosEntrenador);
            await _entrenadorRepo.SaveChangesAsync();

            return Ok("Entrenador actualizado correctamente.");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var entrenador = await _entrenadorRepo.GetByIdAsync(id);

            if (entrenador == null)
            {
                return BadRequest($"El entrenador con ID {id} no existe.");
            }

            await _entrenadorRepo.DeleteAsync(entrenador);
            await _entrenadorRepo.SaveChangesAsync();

            return NoContent();
        }
    }
}
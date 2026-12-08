using ExaFinal_SandovalRamos.Entidades;
using ExaFinal_SandovalRamos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaFinal_SandovalRamos.Controllers
{
    [ApiController]
    [Route("api/asistencias")]
    [Authorize(Roles = "ADMIN,ENTRENADOR")]
    public class AsistenciasController : ControllerBase
    {
        private readonly IRepository<Asistencia> _asistenciaRepo;

        public AsistenciasController(IRepository<Asistencia> asistenciaRepo)
        {
            _asistenciaRepo = asistenciaRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Asistencia>>> Get()
        {
            var asistencias = await _asistenciaRepo.GetAllAsync();
            return Ok(asistencias);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Asistencia>> Get(int id)
        {
            var asistencia = await _asistenciaRepo.GetByIdAsync(id);
            if (asistencia == null)
                return NotFound($"La asistencia con ID {id} no existe.");

            return Ok(asistencia);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Asistencia asistencia)
        {
            await _asistenciaRepo.AddAsync(asistencia);
            await _asistenciaRepo.SaveChangesAsync();
            return Ok("Asistencia registrada correctamente.");
        }

        [HttpPut]
        public async Task<ActionResult> Put(Asistencia asistencia)
        {
            var datosAsistencia = await _asistenciaRepo.GetByIdAsync(asistencia.AsistenciaId);
            if (datosAsistencia == null)
                return BadRequest($"La asistencia con ID {asistencia.AsistenciaId} no existe.");

            datosAsistencia.SocioId = asistencia.SocioId;
            datosAsistencia.FechaHoraEntrada = asistencia.FechaHoraEntrada;
            datosAsistencia.FechaHoraSalida = asistencia.FechaHoraSalida;
            datosAsistencia.Observaciones = asistencia.Observaciones;
            datosAsistencia.RegistradaPorUserId = asistencia.RegistradaPorUserId;

            await _asistenciaRepo.UpdateAsync(datosAsistencia);
            await _asistenciaRepo.SaveChangesAsync();
            return Ok("Asistencia actualizada correctamente.");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var asistencia = await _asistenciaRepo.GetByIdAsync(id);
            if (asistencia == null)
                return BadRequest($"La asistencia con ID {id} no existe.");

            await _asistenciaRepo.DeleteAsync(asistencia);
            await _asistenciaRepo.SaveChangesAsync();
            return NoContent();
        }
    }
}
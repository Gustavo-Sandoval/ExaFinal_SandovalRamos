using ExaFinal_SandovalRamos.Entidades;
using ExaFinal_SandovalRamos.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaFinal_SandovalRamos.Controllers
{
    [ApiController]
    [Route("api/socios")]
    [Authorize(Roles = "ADMIN")]
    public class SociosController : ControllerBase
    {
        private readonly IRepository<Socio> _socioRepo;

        public SociosController(IRepository<Socio> socioRepo)
        {
            _socioRepo = socioRepo;
        }

        // LISTAR TODOS LOS SOCIOS
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Socio>>> Get()
        {
            var socios = await _socioRepo.GetAllAsync();
            return Ok(socios);
        }

        // BUSCAR SOCIO POR ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Socio>> Get(int id)
        {
            var socio = await _socioRepo.GetByIdAsync(id);

            if (socio == null)
            {
                return NotFound($"El socio con ID {id} no existe.");
            }

            return Ok(socio);
        }

        // REGISTRAR SOCIO
        [HttpPost]
        public async Task<ActionResult> Post(Socio socio)
        {
            await _socioRepo.AddAsync(socio);
            await _socioRepo.SaveChangesAsync();

            return Ok("Socio registrado correctamente.");
        }

        // ACTUALIZAR SOCIO
        [HttpPut]
        public async Task<ActionResult> Put(Socio socio)
        {
            var datosSocio = await _socioRepo.GetByIdAsync(socio.SocioId);

            if (datosSocio == null)
            {
                return BadRequest($"El socio con ID {socio.SocioId} no existe.");
            }

            datosSocio.UserId = socio.UserId;
            datosSocio.FechaNacimiento = socio.FechaNacimiento;
            datosSocio.Genero = socio.Genero;
            datosSocio.AlturaCm = socio.AlturaCm;
            datosSocio.PesoKg = socio.PesoKg;
            datosSocio.EmergenciaNombre = socio.EmergenciaNombre;
            datosSocio.EmergenciaTelefono = socio.EmergenciaTelefono;
            datosSocio.FechaRegistro = socio.FechaRegistro;
            datosSocio.IsActive = socio.IsActive;

            await _socioRepo.UpdateAsync(datosSocio);
            await _socioRepo.SaveChangesAsync();

            return Ok("Socio actualizado correctamente.");
        }

        // ELIMINAR SOCIO
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var socio = await _socioRepo.GetByIdAsync(id);

            if (socio == null)
            {
                return BadRequest($"El socio con ID {id} no existe.");
            }

            await _socioRepo.DeleteAsync(socio);
            await _socioRepo.SaveChangesAsync();

            return NoContent();
        }
    }
}
using API.Semaforo.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Objetos.Semaforo;

namespace API.Semaforo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorCamaraController : ControllerBase
    {
        private readonly ISensorCamaraServicio _servicio;

        public SensorCamaraController(ISensorCamaraServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public ActionResult<List<SensorCamara>> ObtenerTodos()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<SensorCamara> ObtenerPorId(int id)
        {
            var sensor = _servicio.ObtenerPorId(id);
            if (sensor == null)
                return NotFound($"No se encontró la cámara con Id {id}");
            return Ok(sensor);
        }

        [HttpPost]
        public ActionResult<SensorCamara> Agregar([FromBody] SensorCamara sensor)
        {
            var creado = _servicio.Agregar(sensor);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.IdSensor }, creado);
        }

        [HttpPut("{id}")]
        public ActionResult Actualizar(int id, [FromBody] SensorCamara sensor)
        {
            var resultado = _servicio.Actualizar(id, sensor);
            if (!resultado)
                return NotFound($"No se encontró la cámara con Id {id}");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Eliminar(int id)
        {
            var resultado = _servicio.Eliminar(id);
            if (!resultado)
                return NotFound($"No se encontró la cámara con Id {id}");
            return NoContent();
        }
    }
}

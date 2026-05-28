using API.Semaforo.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Objetos.Semaforo;

namespace API.Semaforo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorMovimientoController : ControllerBase
    {
        private readonly ISensorMovimientoServicio _servicio;

        public SensorMovimientoController(ISensorMovimientoServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public ActionResult<List<SensorMovimiento>> ObtenerTodos()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<SensorMovimiento> ObtenerPorId(int id)
        {
            var sensor = _servicio.ObtenerPorId(id);
            if (sensor == null)
                return NotFound($"No se encontró el sensor de movimiento con Id {id}");
            return Ok(sensor);
        }

        [HttpPost]
        public ActionResult<SensorMovimiento> Agregar([FromBody] SensorMovimiento sensor)
        {
            var creado = _servicio.Agregar(sensor);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.IdSensor }, creado);
        }

        [HttpPut("{id}")]
        public ActionResult Actualizar(int id, [FromBody] SensorMovimiento sensor)
        {
            var resultado = _servicio.Actualizar(id, sensor);
            if (!resultado)
                return NotFound($"No se encontró el sensor de movimiento con Id {id}");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Eliminar(int id)
        {
            var resultado = _servicio.Eliminar(id);
            if (!resultado)
                return NotFound($"No se encontró el sensor de movimiento con Id {id}");
            return NoContent();
        }
    }
}

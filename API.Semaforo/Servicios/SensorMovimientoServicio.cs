using API.Semaforo.Interfaces;
using Datos.Semaforo;
using Objetos.Semaforo;

namespace API.Semaforo.Servicios
{
    public class SensorMovimientoServicio : ISensorMovimientoServicio
    {
        private readonly SensorMovimientoRepositorio _repositorio;

        public SensorMovimientoServicio()
        {
            _repositorio = new SensorMovimientoRepositorio();
        }

        public List<SensorMovimiento> ObtenerTodos() =>
            _repositorio.ObtenerTodos();

        public SensorMovimiento? ObtenerPorId(int id) =>
            _repositorio.ObtenerPorId(id);

        public SensorMovimiento Agregar(SensorMovimiento sensor) =>
            _repositorio.Agregar(sensor);

        public bool Actualizar(int id, SensorMovimiento sensor) =>
            _repositorio.Actualizar(id, sensor);

        public bool Eliminar(int id) =>
            _repositorio.Eliminar(id);
    }
}

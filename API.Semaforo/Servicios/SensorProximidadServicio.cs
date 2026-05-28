using API.Semaforo.Interfaces;
using Datos.Semaforo;
using Objetos.Semaforo;

namespace API.Semaforo.Servicios
{
    public class SensorProximidadServicio : ISensorProximidadServicio
    {
        private readonly SensorProximidadRepositorio _repositorio;

        public SensorProximidadServicio()
        {
            _repositorio = new SensorProximidadRepositorio();
        }

        public List<SensorProximidad> ObtenerTodos() =>
            _repositorio.ObtenerTodos();

        public SensorProximidad? ObtenerPorId(int id) =>
            _repositorio.ObtenerPorId(id);

        public SensorProximidad Agregar(SensorProximidad sensor) =>
            _repositorio.Agregar(sensor);

        public bool Actualizar(int id, SensorProximidad sensor) =>
            _repositorio.Actualizar(id, sensor);

        public bool Eliminar(int id) =>
            _repositorio.Eliminar(id);
    }
}

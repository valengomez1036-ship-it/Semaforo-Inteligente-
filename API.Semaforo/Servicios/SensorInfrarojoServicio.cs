using API.Semaforo.Interfaces;
using Datos.Semaforo;
using Objetos.Semaforo;

namespace API.Semaforo.Servicios
{
    public class SensorInfrarojoServicio : ISensorInfrarojoServicio
    {
        private readonly SensorInfrarojoRepositorio _repositorio;

        public SensorInfrarojoServicio()
        {
            _repositorio = new SensorInfrarojoRepositorio();
        }

        public List<SensorInfrarojo> ObtenerTodos() =>
            _repositorio.ObtenerTodos();

        public SensorInfrarojo? ObtenerPorId(int id) =>
            _repositorio.ObtenerPorId(id);

        public SensorInfrarojo Agregar(SensorInfrarojo sensor) =>
            _repositorio.Agregar(sensor);

        public bool Actualizar(int id, SensorInfrarojo sensor) =>
            _repositorio.Actualizar(id, sensor);

        public bool Eliminar(int id) =>
            _repositorio.Eliminar(id);
    }
}

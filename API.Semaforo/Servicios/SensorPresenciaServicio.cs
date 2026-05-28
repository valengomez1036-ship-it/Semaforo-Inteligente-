using API.Semaforo.Interfaces;
using Datos.Semaforo;
using Objetos.Semaforo;

namespace API.Semaforo.Servicios
{
    public class SensorPresenciaServicio : ISensorPresenciaServicio
    {
        private readonly SensorPresenciaRepositorio _repositorio;

        public SensorPresenciaServicio()
        {
            _repositorio = new SensorPresenciaRepositorio();
        }

        public List<SensorPresencia> ObtenerTodos() =>
            _repositorio.ObtenerTodos();

        public SensorPresencia? ObtenerPorId(int id) =>
            _repositorio.ObtenerPorId(id);

        public SensorPresencia Agregar(SensorPresencia sensor) =>
            _repositorio.Agregar(sensor);

        public bool Actualizar(int id, SensorPresencia sensor) =>
            _repositorio.Actualizar(id, sensor);

        public bool Eliminar(int id) =>
            _repositorio.Eliminar(id);
    }
}

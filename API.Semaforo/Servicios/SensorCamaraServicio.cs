using API.Semaforo.Interfaces;
using Datos.Semaforo;
using Objetos.Semaforo;

namespace API.Semaforo.Servicios
{
    public class SensorCamaraServicio : ISensorCamaraServicio
    {
        private readonly SensorCamaraRepositorio _repositorio;

        public SensorCamaraServicio()
        {
            _repositorio = new SensorCamaraRepositorio();
        }

        public List<SensorCamara> ObtenerTodos() =>
            _repositorio.ObtenerTodos();

        public SensorCamara? ObtenerPorId(int id) =>
            _repositorio.ObtenerPorId(id);

        public SensorCamara Agregar(SensorCamara sensor) =>
            _repositorio.Agregar(sensor);

        public bool Actualizar(int id, SensorCamara sensor) =>
            _repositorio.Actualizar(id, sensor);

        public bool Eliminar(int id) =>
            _repositorio.Eliminar(id);
    }
}

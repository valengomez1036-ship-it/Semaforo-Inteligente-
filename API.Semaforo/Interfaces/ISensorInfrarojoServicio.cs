using Objetos.Semaforo;

namespace API.Semaforo.Interfaces
{
    public interface ISensorInfrarojoServicio
    {
        List<SensorInfrarojo> ObtenerTodos();
        SensorInfrarojo? ObtenerPorId(int id);
        SensorInfrarojo Agregar(SensorInfrarojo sensor);
        bool Actualizar(int id, SensorInfrarojo sensor);
        bool Eliminar(int id);
    }
}

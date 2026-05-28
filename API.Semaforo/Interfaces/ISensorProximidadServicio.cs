using Objetos.Semaforo;

namespace API.Semaforo.Interfaces
{
    public interface ISensorProximidadServicio
    {
        List<SensorProximidad> ObtenerTodos();
        SensorProximidad? ObtenerPorId(int id);
        SensorProximidad Agregar(SensorProximidad sensor);
        bool Actualizar(int id, SensorProximidad sensor);
        bool Eliminar(int id);
    }
}

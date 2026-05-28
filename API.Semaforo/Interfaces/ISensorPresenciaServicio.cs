using Objetos.Semaforo;

namespace API.Semaforo.Interfaces
{
    public interface ISensorPresenciaServicio
    {
        List<SensorPresencia> ObtenerTodos();
        SensorPresencia? ObtenerPorId(int id);
        SensorPresencia Agregar(SensorPresencia sensor);
        bool Actualizar(int id, SensorPresencia sensor);
        bool Eliminar(int id);
    }
}

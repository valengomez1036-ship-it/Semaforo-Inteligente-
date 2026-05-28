using Objetos.Semaforo;

namespace API.Semaforo.Interfaces
{
    public interface ISensorMovimientoServicio
    {
        List<SensorMovimiento> ObtenerTodos();
        SensorMovimiento? ObtenerPorId(int id);
        SensorMovimiento Agregar(SensorMovimiento sensor);
        bool Actualizar(int id, SensorMovimiento sensor);
        bool Eliminar(int id);
    }
}

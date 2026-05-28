using Objetos.Semaforo;

namespace API.Semaforo.Interfaces
{
    public interface ISensorCamaraServicio
    {
        List<SensorCamara> ObtenerTodos();
        SensorCamara? ObtenerPorId(int id);
        SensorCamara Agregar(SensorCamara sensor);
        bool Actualizar(int id, SensorCamara sensor);
        bool Eliminar(int id);
    }
}

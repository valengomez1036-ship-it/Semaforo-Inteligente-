using Objetos.Semaforo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Datos.Semaforo
{
    public class SensorProximidadRepositorio
    {
        private static List<SensorProximidad> _datos = new List<SensorProximidad>
        {
            new SensorProximidad { IdSensor=1, Nombre="PROX-001", Ubicacion="Carrera 5 Calle 10 Norte", Activo=true, 
                FechaRegistro=DateTime.Now.AddDays(-30), Estado="Normal", DistanciaCm=45.5, UmbralAlertalCm=20.0, TipoDeteccion="Ultrasonico" },
            new SensorProximidad { IdSensor=2, Nombre="PROX-002", Ubicacion="Carrera 5 Calle 10 Sur",  Activo=true, 
                FechaRegistro=DateTime.Now.AddDays(-25), Estado="Alerta", DistanciaCm=15.2, UmbralAlertalCm=20.0, TipoDeteccion="Laser" },
            new SensorProximidad { IdSensor=3, Nombre="PROX-003", Ubicacion="Carrera 5 Calle 10 Este", Activo=false,
                FechaRegistro=DateTime.Now.AddDays(-10), Estado="Normal", DistanciaCm=80.0, UmbralAlertalCm=25.0, TipoDeteccion="Infrarrojo" }
        };

        public List<SensorProximidad> ObtenerTodos() => _datos;

        public SensorProximidad? ObtenerPorId(int id) =>
            _datos.FirstOrDefault(s => s.IdSensor == id);

        public SensorProximidad Agregar(SensorProximidad sensor)
        {
            sensor.IdSensor = _datos.Any() ? _datos.Max(s => s.IdSensor) + 1 : 1;
            sensor.FechaRegistro = DateTime.Now;
            _datos.Add(sensor);
            return sensor;
        }

        public bool Actualizar(int id, SensorProximidad sensor)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return false;
            existente.Nombre = sensor.Nombre;
            existente.Ubicacion = sensor.Ubicacion;
            existente.Activo = sensor.Activo;
            existente.Estado = sensor.Estado;
            existente.DistanciaCm = sensor.DistanciaCm;
            existente.UmbralAlertalCm = sensor.UmbralAlertalCm;
            existente.TipoDeteccion = sensor.TipoDeteccion;
            return true;
        }

        public bool Eliminar(int id)
        {
            var sensor = ObtenerPorId(id);
            if (sensor == null) return false;
            _datos.Remove(sensor);
            return true;
        }
    }
}

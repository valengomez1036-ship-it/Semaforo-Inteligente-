using Objetos.Semaforo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Datos.Semaforo
{
    public class SensorInfrarojoRepositorio
    {
        private static List<SensorInfrarojo> _datos = new List<SensorInfrarojo>
        {
            new SensorInfrarojo { IdSensor=1, Nombre="IR-001", Ubicacion="Carril 1 Norte", Activo=true,
                FechaRegistro=DateTime.Now.AddDays(-15), Estado="Normal",  TemperaturaC=28.5, RangoMetros=5.0,  ObjetoDetectado=false, LongitudOndaNm=940 },
            new SensorInfrarojo { IdSensor=2, Nombre="IR-002", Ubicacion="Carril 2 Norte", Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-12), Estado="Alerta",  TemperaturaC=45.1, RangoMetros=5.0,  ObjetoDetectado=true,  LongitudOndaNm=850 },
            new SensorInfrarojo { IdSensor=3, Nombre="IR-003", Ubicacion="Carril 1 Sur",   Activo=false, 
                FechaRegistro=DateTime.Now.AddDays(-5),  Estado="Critico", TemperaturaC=72.3, RangoMetros=3.5,  ObjetoDetectado=true,  LongitudOndaNm=940 }
        };

        public List<SensorInfrarojo> ObtenerTodos() => _datos;

        public SensorInfrarojo? ObtenerPorId(int id) =>
            _datos.FirstOrDefault(s => s.IdSensor == id);

        public SensorInfrarojo Agregar(SensorInfrarojo sensor)
        {
            sensor.IdSensor = _datos.Any() ? _datos.Max(s => s.IdSensor) + 1 : 1;
            sensor.FechaRegistro = DateTime.Now;
            _datos.Add(sensor);
            return sensor;
        }

        public bool Actualizar(int id, SensorInfrarojo sensor)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return false;
            existente.Nombre = sensor.Nombre;
            existente.Ubicacion = sensor.Ubicacion;
            existente.Activo = sensor.Activo;
            existente.Estado = sensor.Estado;
            existente.TemperaturaC = sensor.TemperaturaC;
            existente.RangoMetros = sensor.RangoMetros;
            existente.ObjetoDetectado = sensor.ObjetoDetectado;
            existente.LongitudOndaNm = sensor.LongitudOndaNm;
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

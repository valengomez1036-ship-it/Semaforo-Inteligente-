using Objetos.Semaforo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Datos.Semaforo
{
    public class SensorPresenciaRepositorio
    {
        private static List<SensorPresencia> _datos = new List<SensorPresencia>
        {
            new SensorPresencia { IdSensor=1, Nombre="PRES-001", Ubicacion="Anden Norte",  Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-40), Estado="Normal", PresenciaDetectada=true,  CantidadPersonas=5,  AreaCoberturaMt2=12.0, TipoPresencia="Peatonal",  TiempoPresenciaSegundos=45 },
            new SensorPresencia { IdSensor=2, Nombre="PRES-002", Ubicacion="Anden Sur",    Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-35), Estado="Alerta", PresenciaDetectada=true,  CantidadPersonas=18, AreaCoberturaMt2=15.5, TipoPresencia="Mixta",     TiempoPresenciaSegundos=120 },
            new SensorPresencia { IdSensor=3, Nombre="PRES-003", Ubicacion="Carril Mixto", Activo=false, 
                FechaRegistro=DateTime.Now.AddDays(-5),  Estado="Normal", PresenciaDetectada=false, CantidadPersonas=0,  AreaCoberturaMt2=20.0, TipoPresencia="Vehicular", TiempoPresenciaSegundos=0 }
        };

        public List<SensorPresencia> ObtenerTodos() => _datos;

        public SensorPresencia? ObtenerPorId(int id) =>
            _datos.FirstOrDefault(s => s.IdSensor == id);

        public SensorPresencia Agregar(SensorPresencia sensor)
        {
            sensor.IdSensor = _datos.Any() ? _datos.Max(s => s.IdSensor) + 1 : 1;
            sensor.FechaRegistro = DateTime.Now;
            _datos.Add(sensor);
            return sensor;
        }

        public bool Actualizar(int id, SensorPresencia sensor)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return false;
            existente.Nombre = sensor.Nombre;
            existente.Ubicacion = sensor.Ubicacion;
            existente.Activo = sensor.Activo;
            existente.Estado = sensor.Estado;
            existente.PresenciaDetectada = sensor.PresenciaDetectada;
            existente.CantidadPersonas = sensor.CantidadPersonas;
            existente.AreaCoberturaMt2 = sensor.AreaCoberturaMt2;
            existente.TipoPresencia = sensor.TipoPresencia;
            existente.TiempoPresenciaSegundos = sensor.TiempoPresenciaSegundos;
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

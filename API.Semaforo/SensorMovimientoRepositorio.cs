using Objetos.Semaforo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Datos.Semaforo
{
    public class SensorMovimientoRepositorio
    {
        private static List<SensorMovimiento> _datos = new List<SensorMovimiento>
        {
            new SensorMovimiento { IdSensor=1, Nombre="MOV-001", Ubicacion="Acceso Principal Norte", Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-20), Estado="Normal", MovimientoDetectado=true,  VelocidadKmh=35.2, AnguloDeteccionGrados=120, SensibilidadNivel=7,  UltimaDeteccion=DateTime.Now.AddSeconds(-5) },
            new SensorMovimiento { IdSensor=2, Nombre="MOV-002", Ubicacion="Acceso Principal Sur",   Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-18), Estado="Alerta", MovimientoDetectado=true,  VelocidadKmh=82.5, AnguloDeteccionGrados=90,  SensibilidadNivel=9,  UltimaDeteccion=DateTime.Now.AddSeconds(-2) },
            new SensorMovimiento { IdSensor=3, Nombre="MOV-003", Ubicacion="Cruce Peatonal",         Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-8),  Estado="Normal", MovimientoDetectado=false, VelocidadKmh=0.0,  AnguloDeteccionGrados=180, SensibilidadNivel=5,  UltimaDeteccion=DateTime.Now.AddMinutes(-3) }
        };

        public List<SensorMovimiento> ObtenerTodos() => _datos;

        public SensorMovimiento? ObtenerPorId(int id) =>
            _datos.FirstOrDefault(s => s.IdSensor == id);

        public SensorMovimiento Agregar(SensorMovimiento sensor)
        {
            sensor.IdSensor = _datos.Any() ? _datos.Max(s => s.IdSensor) + 1 : 1;
            sensor.FechaRegistro = DateTime.Now;
            _datos.Add(sensor);
            return sensor;
        }

        public bool Actualizar(int id, SensorMovimiento sensor)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return false;
            existente.Nombre = sensor.Nombre;
            existente.Ubicacion = sensor.Ubicacion;
            existente.Activo = sensor.Activo;
            existente.Estado = sensor.Estado;
            existente.MovimientoDetectado = sensor.MovimientoDetectado;
            existente.VelocidadKmh = sensor.VelocidadKmh;
            existente.AnguloDeteccionGrados = sensor.AnguloDeteccionGrados;
            existente.SensibilidadNivel = sensor.SensibilidadNivel;
            existente.UltimaDeteccion = sensor.UltimaDeteccion;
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

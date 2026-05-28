using Objetos.Semaforo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Datos.Semaforo
{
    public class SensorCamaraRepositorio
    {
        private static List<SensorCamara> _datos = new List<SensorCamara>
        {
            new SensorCamara { IdSensor=1, Nombre="CAM-001", Ubicacion="Semáforo Principal Norte", Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-60), Estado="Normal", Resolucion=8,  FPS=30, VisionNocturna=true,  VehiculosDetectados=12, UrlStream="rtsp://192.168.1.10/cam1" },
            new SensorCamara { IdSensor=2, Nombre="CAM-002", Ubicacion="Semáforo Principal Sur",   Activo=true,  
                FechaRegistro=DateTime.Now.AddDays(-45), Estado="Alerta", Resolucion=12, FPS=60, VisionNocturna=true,  VehiculosDetectados=27, UrlStream="rtsp://192.168.1.11/cam2" },
            new SensorCamara { IdSensor=3, Nombre="CAM-003", Ubicacion="Semáforo Peatonal Este",   Activo=false, 
                FechaRegistro=DateTime.Now.AddDays(-20), Estado="Normal", Resolucion=4,  FPS=15, VisionNocturna=false, VehiculosDetectados=0,  UrlStream="rtsp://192.168.1.12/cam3" }
        };

        public List<SensorCamara> ObtenerTodos() => _datos;

        public SensorCamara? ObtenerPorId(int id) =>
            _datos.FirstOrDefault(s => s.IdSensor == id);

        public SensorCamara Agregar(SensorCamara sensor)
        {
            sensor.IdSensor = _datos.Any() ? _datos.Max(s => s.IdSensor) + 1 : 1;
            sensor.FechaRegistro = DateTime.Now;
            _datos.Add(sensor);
            return sensor;
        }

        public bool Actualizar(int id, SensorCamara sensor)
        {
            var existente = ObtenerPorId(id);
            if (existente == null) return false;
            existente.Nombre = sensor.Nombre;
            existente.Ubicacion = sensor.Ubicacion;
            existente.Activo = sensor.Activo;
            existente.Estado = sensor.Estado;
            existente.Resolucion = sensor.Resolucion;
            existente.FPS = sensor.FPS;
            existente.VisionNocturna = sensor.VisionNocturna;
            existente.VehiculosDetectados = sensor.VehiculosDetectados;
            existente.UrlStream = sensor.UrlStream;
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

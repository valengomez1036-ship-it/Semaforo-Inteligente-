using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public class SensorMovimiento : Sensor
    {
        public bool MovimientoDetectado { get; set; }
        public double VelocidadKmh { get; set; }      
        public double AnguloDeteccionGrados { get; set; }
        public int SensibilidadNivel { get; set; }    
        public DateTime UltimaDeteccion { get; set; }
    }
}

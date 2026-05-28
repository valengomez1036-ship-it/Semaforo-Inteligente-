using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public class SensorCamara : Sensor
    {
        public int Resolucion { get; set; }       
        public int FPS { get; set; }              
        public bool VisionNocturna { get; set; }
        public int VehiculosDetectados { get; set; }
        public string UrlStream { get; set; }     
    }
}

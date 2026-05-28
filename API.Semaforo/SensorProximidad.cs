using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public class SensorProximidad : Sensor
    {
        public double DistanciaCm { get; set; }       
        public double UmbralAlertalCm { get; set; }   
        public string TipoDeteccion { get; set; }     
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public class SensorInfrarojo : Sensor
    {
        public double TemperaturaC { get; set; }       
        public double RangoMetros { get; set; }        
        public bool ObjetoDetectado { get; set; }
        public double LongitudOndaNm { get; set; }     
    }
}

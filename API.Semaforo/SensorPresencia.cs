using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public class SensorPresencia : Sensor
    {
        public bool PresenciaDetectada { get; set; }
        public int CantidadPersonas { get; set; }
        public double AreaCoberturaMt2 { get; set; }  
        public string TipoPresencia { get; set; }     
        public int TiempoPresenciaSegundos { get; set; }
    }
}

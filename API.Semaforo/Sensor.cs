using System;
using System.Collections.Generic;
using System.Text;

namespace Objetos.Semaforo
{
    public abstract class Sensor
    {
        public int IdSensor { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; } 
    }
}

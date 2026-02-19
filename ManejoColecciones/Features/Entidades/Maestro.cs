using System;
using System.Collections.Generic;
using System.Text;

namespace ManejoColecciones.Features.Entidades
{
    public class Maestro
    {
        // Forma larga
        //private string nombre;
        //public string Nombre { get { return nombre; } set { nombre = value; }  }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
        public DateTime FechaIngreso { get; set; }

    }
}

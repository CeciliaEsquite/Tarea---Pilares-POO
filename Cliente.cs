using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea___Pilares_POO.Clases
{
    internal class Cliente
    {
        public string nombre { get; private set; }
        public string correo { get; private set; }

        public Cliente(string nombre, string correo)
        {
            this.nombre = nombre;
            this.correo = correo;
        }
    }
}

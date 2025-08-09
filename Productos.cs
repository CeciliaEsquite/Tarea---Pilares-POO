using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea___Pilares_POO.Clases
{
    internal class Productos
    {
        public string nombre { get; private set; }
        public string categoria { get; private set; }
        public decimal precio { get; private set; }
        public decimal descuento { get; private set; } 

        public Productos(string nombre, string categoria, decimal precio, decimal descuento = 0)
        {
            this.nombre = nombre;
            this.categoria = categoria;
            this.precio = precio;
            this.descuento = descuento;
        }

        public virtual decimal obtener_precio_final()
        {
            return precio - (precio * descuento / 100);
        }
    }

    // Fisico 
    internal class producto_fisico : Productos
    {
        public decimal costo_envio { get; private set; }

        public producto_fisico(string nombre, string categoria, decimal precio, decimal costo_envio, decimal descuento = 0)
            : base(nombre, categoria, precio, descuento)
        {
            this.costo_envio = costo_envio;
        }

        public override decimal obtener_precio_final()
        {
            return base.obtener_precio_final() + costo_envio;
        }
    }

    // Digital
    internal class producto_digital : Productos
    {
        public producto_digital(string nombre, string categoria, decimal precio, decimal descuento = 0)
            : base(nombre, categoria, precio, descuento) { }

        public override decimal obtener_precio_final()
        {
            return base.obtener_precio_final();
        }
    }
}

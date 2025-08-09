using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea___Pilares_POO.Clases
{
    internal class Carrito
    {
        private List<Productos> lista_productos = new List<Productos>();
        private const decimal impuesto = 0.12m; // 12% de IVA

        public void agregar_producto(Productos p)
        {
            lista_productos.Add(p);
        }

        public void eliminar_producto(Productos p)
        {
            lista_productos.Remove(p);
        }

        public void listar_productos()
        {
            Console.WriteLine("\n--- Productos en el carrito ---");
            foreach (var p in lista_productos)
            {
                Console.WriteLine($"{p.nombre} - Q{p.obtener_precio_final():0.00}");
            }
        }

        public decimal calcular_total()
        {
            decimal subtotal = 0;
            foreach (var p in lista_productos)
            {
                subtotal += p.obtener_precio_final();
            }
            return subtotal + (subtotal * impuesto);
        }

        public List<Productos> obtener_productos()
        {
            return lista_productos;
        }
    }
}

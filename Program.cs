using System;

using Tarea___Pilares_POO.Clases;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main(string[] args)
    {
        // Crear cliente
        Cliente cliente1 = new Cliente("Juan Pérez", "juan@example.com");

        // Crear un nuevo carrito y gregar los productos 
        Carrito carrito1 = new Carrito();
        carrito1.agregar_producto(new producto_fisico("Laptop", "Tecnología", 5000, 50, 10));
        carrito1.agregar_producto(new producto_digital("Curso C#", "Educación", 200, 0));

        // generar orden
        Orden orden1 = new Orden(cliente1, carrito1);
        orden1.mostrar_resumen();

        // Seleccionar método de pago
        Ipago metodo_pago = new pago_con_tarjeta("1234-5678-9012-3456", 6000);

        // Procesar pago
        if (metodo_pago.procesar_pago(carrito1.calcular_total()))
        {
            orden1.confirmar_compra();
        }
        else
        {
            orden1.cancelar_compra();
        }
    }
}
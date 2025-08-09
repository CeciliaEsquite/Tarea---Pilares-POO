using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Tarea___Pilares_POO.Clases
{
    interface Ipago
    {
        bool procesar_pago(decimal monto);
    }
    internal class Orden
    {
        

        public Cliente Cliente { get; private set; }
        public Carrito Carrito { get; private set; }
        public bool Confirmada { get; private set; }

        public Orden(Cliente cliente, Carrito carrito)
        {
            Cliente = cliente;
            Carrito = carrito;
            Confirmada = false;
        }

        public void mostrar_resumen()
        {
            Console.WriteLine($"\nOrden para: {Cliente.nombre} - {Cliente.correo}");
            Carrito.listar_productos();
            Console.WriteLine($"Total (con impuestos): Q{Carrito.calcular_total():0.00}");
        }

        public void confirmar_compra()
        {
            Confirmada = true;
            Console.WriteLine("Compra confirmada. ¡Gracias por su compra!");
        }

        public void cancelar_compra()
        {
            Confirmada = false;
            Console.WriteLine("La orden ha sido cancelada.");
        }
    }

    // metodos de pago
    class pago_con_tarjeta : Ipago
    {
        private string numero_tarjeta;
        private decimal saldo_disponible;

        public pago_con_tarjeta(string numero_tarjeta, decimal saldo_disponible)
        {
            this.numero_tarjeta = numero_tarjeta;
            this.saldo_disponible = saldo_disponible;
        }

        public bool procesar_pago(decimal monto)
        {
            if (saldo_disponible >= monto)
            {
                saldo_disponible -= monto;
                Console.WriteLine("Pago con tarjeta realizado con éxito.");
                return true;
            }
            Console.WriteLine("Fondos insuficientes en la tarjeta.");
            return false;
        }
    }

    class pago_con_transferencia : Ipago
    {
        private string numero_cuenta;
        private decimal saldo_disponible;

        public pago_con_transferencia(string numero_cuenta, decimal saldo_disponible)
        {
            this.numero_cuenta = numero_cuenta;
            this.saldo_disponible = saldo_disponible;
        }

        public bool procesar_pago(decimal monto)
        {
            if (saldo_disponible >= monto)
            {
                saldo_disponible -= monto;
                Console.WriteLine("Pago por transferencia realizado con éxito.");
                return true;
            }
            Console.WriteLine("Saldo insuficiente en la cuenta para transferencia.");
            return false;
        }
    }

    class pago_con_puntos : Ipago
    {
        private int puntos_disponibles;
        private const decimal valor_punto = 0.05m; 

        public pago_con_puntos(int puntos_disponibles)
        {
            this.puntos_disponibles = puntos_disponibles;
        }

        public bool procesar_pago(decimal monto)
        {
            int puntos_necesarios = (int)(monto / valor_punto);
            if (puntos_disponibles >= puntos_necesarios)
            {
                puntos_disponibles -= puntos_necesarios;
                Console.WriteLine("Pago con puntos realizado con éxito.");
                return true;
            }
            Console.WriteLine("Puntos insuficientes.");
            return false;
        }
    }
}

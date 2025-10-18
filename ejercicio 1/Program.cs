using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_1
{
    internal class Program
    {
        public static  double montpagar;
        public static  double descuento;
        public static  double totpagar;
        public static void verimonto()
        {
            Console.WriteLine("Bienvenido, ingrese el monto de la compra");
            montpagar = double.Parse(Console.ReadLine());
            if (montpagar >= 500)
                descuento = 0.20;
            else if (montpagar >= 200)
                descuento = 0.10;
            else if (montpagar >= 50)
                descuento = 0.05;
            else
                descuento = 0.0;
            Console.WriteLine("Descuento: " + montpagar * descuento);

        }
        public static void mostrarresumen()
        {
            double montdesc = montpagar * descuento;
            double montofina = montpagar - montdesc;

            Console.WriteLine("***RESUMEN***");
            Console.WriteLine("Monto ingresado: " + montpagar);
            Console.WriteLine("Descuento: " + montdesc);
            Console.WriteLine("Monto total que va pagar es: " + montofina);
        }
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n1:agregar monto" + "\n2:Mostrar resumen" + "\n3:salir del programa");
                Console.WriteLine("seleccione una opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        verimonto(); break;
                    case 2:
                        mostrarresumen(); break;
                    case 3:
                        Console.WriteLine("GRACIAS POR USAR ESTE PROGRAMA");
                        Console.WriteLine("saliendo del programa"); break;
                }
                
            } while (opcion != 3);
        }
    }
}

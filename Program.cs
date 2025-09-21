using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01_FA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            
            Console.Write("Ingrese el código de descuento (1 = Estudiante, 2 = Empleado, 3 = Cliente frecuente): ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;

            
            if (codigo == 1)
            {
                descuento = 0.10; // 10%
            }
            else if (codigo == 2)
            {
                descuento = 0.15; // 15%
            }
            else if (codigo == 3)
            {
                descuento = 0.20; // 20%
            }
            else
            {
                Console.WriteLine("Código no válido. No se aplicará descuento.");
            }

            
            double precioConDescuento = precio - (precio * descuento);

            
            if (precio > 500 && descuento > 0)
            {
                precioConDescuento = precioConDescuento - (precioConDescuento * 0.05);
            }

            
            Console.WriteLine($"El precio final es: {precioConDescuento:F2}");

            Console.ReadKey();
        }
    }
}

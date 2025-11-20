using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Crea un menu para un restaurante con 15 productos. El menu se repite cada vez se realiza una venta.
// Debes almacenar las ventas en un arreglar y mostrar al final el total de las ventas por cada producto y el total de ventas general

namespace Restaurante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  ventas de cada producto
            int[] ventas = new int[15];

            // Arreglo con los productos y precios
            string[] productos = {
                "1. Mangu Majado             - RD$210",
                "2. Pizza                    - RD$200",
                "3. Picapollo                - RD$250",
                "4. Batida                   - RD$80",
                "5. Refresco cocacola        - RD$50",
                "6. Papas fritas             - RD$70",
                "7. Empanada                 - RD$40",
                "8. Bizcocho                 - RD$120",
                "9. Sandwich                 - RD$130",
                "10. Pollo frito             - RD$180",
                "11. Ensalada                - RD$90",
                "12. Café                    - RD$30",
                "13. Helado                  - RD$60",
                "14. Jugo natural            - RD$55",
                "15. Cerveza                 - RD$155"
            };

            int[] precios = { 210, 200, 250, 80, 50, 70, 40, 120, 130, 180, 90, 30, 60, 55, 155 };

            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("----- MENÚ DEL RESTAURANTE ------");
                for (int i = 0; i < productos.Length; i++)
                {
                    Console.WriteLine(productos[i]);
                }

                Console.Write("\nSeleccione un producto (1-15): ");
                int opcion;

                if (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 15)
                {
                    Console.WriteLine("Opción inválida. Presione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                // Registrar la venta
                ventas[opcion - 1]++;

                Console.WriteLine("\nVenta registrada correctamente.");
                Console.Write("¿Desea realizar otra venta? ( si / no ): ");

                string respuesta = Console.ReadLine().ToLower();
                if (respuesta != "si")
                {
                    continuar = false;
                }
            }

            // Total de ventas por producto
            Console.Clear();
            Console.WriteLine("--- REPORTE DE VENTAS ---\n");

            int totalGeneral = 0;

            for (int i = 0; i < ventas.Length; i++)
            {
                int totalProducto = ventas[i] * precios[i];
                totalGeneral += totalProducto;

                Console.WriteLine($"{productos[i]}  | Vendidos: {ventas[i]} | Total: RD${totalProducto}");
            }

            Console.WriteLine("\n-------------------------------------");
            Console.WriteLine($"TOTAL GENERAL DE VENTAS: RD${totalGeneral}");
            Console.WriteLine("---------------------------------------\n");

            Console.WriteLine("Presione ENTER para salir.");
            Console.ReadLine();

        }
    }
}

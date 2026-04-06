using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Semana03_Teoria_Cilo04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int op = 0;
            ListaDoble AJ = new ListaDoble();

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[-------Menu de opciones-------]");
                Thread.Sleep(500);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1. Insertar elemento");
                Console.WriteLine("2. Mostrar primero = ultimo");
                Console.WriteLine("3. Mostrar ultimo = primero");
                Console.WriteLine("4. Buscar elemento");
                Console.WriteLine("5. Eliminar elemento");
                Console.WriteLine("0. Salir");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Ingrese una opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        Console.WriteLine("¡Hasta pronto!");
                        break;

                        case 1:
                        Console.WriteLine("");
                            int n;
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Ingrese un numero para insertar: ");
                            n = int.Parse(Console.ReadLine());
                            AJ.Insertar(n);
                            break;

                        case 2:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Mostrando elementos de primero a ultimo...");
                            AJ.Mostrar_PUC();
                        break;

                        case 3:
                            Console.ForegroundColor= ConsoleColor.Green;
                            Console.WriteLine("Mostrando elementos de ultimo a primero...");
                            AJ.Mostrar_UPC();
                            break;

                        case 4:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Ingrese un numero para buscar: ");
                        int buscar = int.Parse(Console.ReadLine());
                        AJ.buscar(buscar);
                            break;

                        case 5:
                            Console.Clear();
                            Console.WriteLine("Ingrese un numero para eliminar: ");
                        int eliminar = int.Parse(Console.ReadLine());
                        AJ.Eliminar(eliminar);
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("[-------Opcion no valida-------]");
                        Console.WriteLine("(ง'̀-'́)ง");
                        break;
                }
                Console.ReadKey();
            } while (op != 0);
        }
    }
}

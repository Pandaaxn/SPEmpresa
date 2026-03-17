using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SPEmpresa.InfoEmpleados;

namespace SPEmpresa
{
    internal class Program
    {
        /// <summary>
        /// DEGH 17/03/26
        /// en el program se encuentra la función principal del programa,
        /// donde se muestra un menú para gestionar empleados,
        /// </summary>
       
        static void Main(string[] args)
        {
            GestorEmpleados gestor = new GestorEmpleados();
            int opc;

            do
            {
                Console.WriteLine("\n--- Menú Gestión de Empleados ---");
                Console.WriteLine("1. Agregar nuevo empleado");
                Console.WriteLine("2. Buscar empleado por ID");
                Console.WriteLine("3. Buscar empleados por Departamento");
                Console.WriteLine("4. Mostrar todos los empleados de la lista");
                Console.WriteLine("5. Salir :) ");
                Console.Write("Selecciona solo una opción: ");

                try
                {
                    opc = int.Parse(Console.ReadLine());
                }
                catch
                {
                    opc = 0;
                }
                switch (opc)
                {
                    case 1:
                        gestor.AgregarEmpleado();
                        break;

                    case 2:
                        gestor.BuscarPorId();
                        break;

                    case 3:
                        gestor.BuscarPorDepartamento();
                        break;

                    case 4:
                        gestor.MostrarTodos();
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida, intente de nuevo.");
                        break;
                }

            } while (opc!= 5);


        }
    }
}

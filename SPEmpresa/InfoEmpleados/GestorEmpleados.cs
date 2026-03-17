using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPEmpresa.InfoEmpleados
{
    /// <summary>
    /// en esta clase se gestiona la lista de empleados,
    /// permitiendo agregar nuevos empleados,
    /// buscar por ID o departamento,
    /// y mostrar todos los empleados registrados.
    /// </summary>
    internal class GestorEmpleados
    {
        private List<Empleado> listaEmpleados = new List<Empleado>();
        private int contadorId = 1;

        public void AgregarEmpleado()
        {
            try
            {
                Console.Write("Ingresa nombre del empleado: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingresa departamento: ");
                string departamento = Console.ReadLine();

                Console.Write("Ingresa el sueldo: ");
                double sueldo = double.Parse(Console.ReadLine());
                Empleado nuevo = new Empleado
                {
                    Id = contadorId++,
                    Nombre = nombre,
                    Departamento = departamento,
                    Sueldo = sueldo
                };

                listaEmpleados.Add(nuevo);
                Console.WriteLine("Empleado agregado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al agregar empleado: " + ex.Message);
            }
        }
        public void BuscarPorId()
        {
            try
            {
                Console.Write("Ingrese el ID a buscar: ");
                int id = int.Parse(Console.ReadLine());

                Empleado encontrado = listaEmpleados.Find(e => e.Id == id);

                if (encontrado != null)
                    encontrado.MostrarInfo();
                else
                    Console.WriteLine("Empleado no encontrado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la búsqueda :( " + ex.Message);
            }
        }
        public void BuscarPorDepartamento()
        {
            try
            {
                Console.Write("Ingresa el departamento a buscar: ");
                string depto = Console.ReadLine();

                var empleadosDepto = listaEmpleados.FindAll(e => e.Departamento.Equals(depto, StringComparison.OrdinalIgnoreCase));

                if (empleadosDepto.Count > 0)
                {
                    foreach (var emp in empleadosDepto)
                        emp.MostrarInfo();
                }
                else
                {
                    Console.WriteLine("No se encontraron empleados en ese departamento.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la búsqueda: " + ex.Message);
            }
        }
        public void MostrarTodos()
        {
            if (listaEmpleados.Count == 0)
                Console.WriteLine("Aun no hay empleados en la lista.");
            else
            {
                foreach (var emp in listaEmpleados)
                    emp.MostrarInfo();
            }
        }


    }
}

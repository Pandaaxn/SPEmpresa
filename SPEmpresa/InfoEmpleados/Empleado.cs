using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPEmpresa.InfoEmpleados
{
    /// <summary>
    /// en esta clase se define la Información de un empleado,
    /// con propiedades como ID, nombre, departamento y sueldo.
    /// </summary>
    internal class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public double Sueldo { get; set; }

        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {Id}, Nombre: {Nombre}, Departamento: {Departamento}, Sueldo: {Sueldo}");
        }


    }
}

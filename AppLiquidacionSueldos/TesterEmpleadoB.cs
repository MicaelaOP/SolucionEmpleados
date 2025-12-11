using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLiquidacionSueldos
{
    internal class TesterEmpleadoB
    {
        public static void EjecutarB()
        {
            Console.Write("Ingrese el legajo: ");
            int leg = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese la cantidad de horas trabajadas: ");
            int horas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el valor de la hora: ");
            double valor = Convert.ToDouble(Console.ReadLine());

            // Constructor con 1 parámetro
            Empleado emp = new Empleado(leg);

            // Establecemos valores usando métodos
            emp.establecerCantHoras(horas);
            emp.establecerValorHora(valor);

            Console.WriteLine("--------------");
            Console.WriteLine("Legajo: " + emp.obtenerLegajo());
            Console.WriteLine("Sueldo: $" + emp.obtenerSueldo());
        }
    }
}

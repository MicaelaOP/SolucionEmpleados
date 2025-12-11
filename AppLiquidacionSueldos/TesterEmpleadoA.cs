using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLiquidacionSueldos
{
    internal class TesterEmpleadoA
    {
        public static void EjecutarA()
        {
            Console.Write("Legajo: ");
            int leg = int.Parse(Console.ReadLine());

            Console.Write("Horas trabajadas: ");
            int horas = int.Parse(Console.ReadLine());

            Console.Write("Valor de la hora: ");
            double valor = double.Parse(Console.ReadLine());

            Empleado emp = new Empleado(leg, horas, valor);

            Console.WriteLine("Legajo: " + emp.obtenerLegajo());
            Console.WriteLine("Sueldo: $" + emp.obtenerSueldo());
        }
        
    }
}

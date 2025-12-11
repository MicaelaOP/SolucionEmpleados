using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AppLiquidacionSueldos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("3 PARAMETROS");
            TesterEmpleadoA.EjecutarA();
            Console.WriteLine();
            Console.WriteLine("1 PARAMETRO");
            TesterEmpleadoB.EjecutarB();
            Console.WriteLine();
        }
    }
}


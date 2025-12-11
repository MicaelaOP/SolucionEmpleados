using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLiquidacionSueldos
{
    public class Empleado
    {
        #region Atributos

        private int legajo;
        private int cantHoras;
        private double valorHora;

        #endregion
        #region Constructor
        public Empleado(int leg)
        {
            legajo = leg;
            cantHoras = 0;
            valorHora = 0;
        }

        public Empleado(int leg, int cantH, double valorH)
        {
            legajo = leg;
            cantHoras = cantH;
            valorHora = valorH;
        }
        #endregion
        #region Comandos
        public void establecerValorHora(double v)
        {
            valorHora = v;
        }

        public void establecerCantHoras(int ch)
        {
            cantHoras = ch;
        }
        #endregion Consultas
        public int obtenerLegajo()
        {
            return legajo;
        }

        public int obtenerCantHoras()
        {
            return cantHoras;
        }

        public double obtenerValorHoras()
        {
            return valorHora;
        }

        public double obtenerSueldo()
        {
            return cantHoras * valorHora;
        }
        
    }
}

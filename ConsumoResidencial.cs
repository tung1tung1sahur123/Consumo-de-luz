using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class ConsumoResidencial : Consumo
    {
        private const double Tarifa = 0.10; // $0.10 por kWh

        public override double CalcularCosto()
        {
            return ConsumoKwh * Tarifa;
        }
    }
}

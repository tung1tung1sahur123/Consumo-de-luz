using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public abstract class Consumo
    {
        // Atributo privado
        private double consumoKwh;

        // Consumo
        public double ConsumoKwh
        {
            get { return consumoKwh; }
            set
            {
                if (value > 0)
                    consumoKwh = value;
                else
                    throw new ArgumentException("El consumo debe ser mayor a 0.");
            }
        }

        // Método virtual
        public virtual double CalcularCosto()
        {
            return 0;
        }
    }
}
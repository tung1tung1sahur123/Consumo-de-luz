using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Tipos de usuario
            UsuarioCTxT.Items.Add("Residencial");
            UsuarioCTxT.Items.Add("Comercial");
            UsuarioCTxT.Items.Add("Industrial");
            UsuarioCTxT.SelectedIndex = 0;

            // Costo total
            TotalLbl2.Text = "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validar que el TextBox no esté vacío
            if (string.IsNullOrWhiteSpace(ConsumoTxT.Text))
            {
                MessageBox.Show("Por favor ingresa un valor de consumo.",
                                "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que sea un número válido
            if (!double.TryParse(ConsumoTxT.Text, out double kwh))
            {
                MessageBox.Show("Ingresa un número válido.",
                                "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //Referencia de tipo base Consumo
                Consumo consumo;

                switch (UsuarioCTxT.SelectedItem.ToString())
                {
                    case "Residencial":
                        consumo = new ConsumoResidencial();
                        break;
                    case "Comercial":
                        consumo = new ConsumoComercial();
                        break;
                    case "Industrial":
                        consumo = new ConsumoIndustrial();
                        break;
                    default:
                        MessageBox.Show("Selecciona un tipo de usuario válido.");
                        return;
                }

                // Asignar valor (la propiedad valida que sea > 0)
                consumo.ConsumoKwh = kwh;

                // Calcular y mostrar el costo
                double costo = consumo.CalcularCosto();
                TotalLbl2.Text = $"${costo:F2}";
            }
            catch (ArgumentException ex)
            {
                // Captura la validación de la propiedad 
                MessageBox.Show(ex.Message, "Valor inválido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}

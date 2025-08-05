using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULADORA2_CS
{
    public partial class BASE : Form
    {
        public BASE()
        {
            InitializeComponent();

            cmbOperacion.Items.Add("Suma");
            cmbOperacion.Items.Add("Resta");
            cmbOperacion.Items.Add("Multiplicación");
            cmbOperacion.Items.Add("División");
        }

        private void TÍTULO_Click(object sender, EventArgs e)
        {

        }

        private void txtNumero2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener los valores numéricos
                double num1 = Convert.ToDouble(txtNumero1.Text);
                double num2 = Convert.ToDouble(txtNumero2.Text);

                // Obtener la operación seleccionada

                if (cmbOperacion.SelectedItem == null)
                {
                    MessageBox.Show("Por favor selecciona una operación.");
                    return;
                }

                string operacion = cmbOperacion.SelectedItem.ToString();

                double resultado = 0;


                // Realizar la operación
                switch (operacion)
                {
                    case "Suma":
                        resultado = num1 + num2;
                        break;
                    case "Resta":
                        resultado = num1 - num2;
                        break;
                    case "Multiplicación":
                        resultado = num1 * num2;
                        break;
                    case "División":
                        if (num2 != 0)
                            resultado = num1 / num2;
                        else
                            MessageBox.Show("No se puede dividir entre cero.");
                        break;
                    default:
                        MessageBox.Show("Seleccione una operación válida.");
                        break;
                }

                // Mostrar el resultado
                txtResultado.Text = resultado.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbOperacion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNumero1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

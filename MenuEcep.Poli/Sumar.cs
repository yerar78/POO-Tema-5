using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MenuEcep.Poli_
{
    public partial class Sumar : Form
    {
        public Sumar()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Convertimos el texto de las cajitas a números
                int numero1 = int.Parse(listView1.Text);
                int numero2 = int.Parse(listView1.Text);

                // 2. Realizamos la suma
                int resultado = numero1 + numero2;

                // 3. Creamos el formato "1 + 2 = 3" y lo mandamos al ListView
                string operacion = $"{numero1} + {numero2} = {resultado}";
                listView1.Items.Add(operacion);

                // Opcional: Limpiar los textboxes para la siguiente suma
                listView1.Clear();
                listView1.Clear();
            }
            catch (FormatException)
            {
                // Esto atrapa el error si el usuario deja vacío o pone letras
                MessageBox.Show("¡Ojo! Debes ingresar solo números enteros.");
            }
            catch (Exception ex)
            {
                // Atrapa cualquier otro error inesperado
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }
    }
    
}

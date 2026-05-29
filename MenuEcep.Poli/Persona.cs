using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MenuEcep.Poli_
{
    public partial class Persona : Form
    {
        public Persona()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Obtener datos
                string nombrePersona = textBox1.Text;

                if (string.IsNullOrWhiteSpace(nombrePersona))
                {
                    throw new Exception("El nombre no puede estar vacío.");
                }

                // Convertir edad a número
                int edad = int.Parse(textBox2.Text);

                // 2. Crear la fila y sus sub-elementos
                ListViewItem fila = new ListViewItem(nombrePersona); // Esto va a la Columna 1
                fila.SubItems.Add(edad.ToString());                // Esto va a la Columna 2


                // 3. Agregar la fila completa al ListView
                listView1.Items.Add(fila);

                // Limpiar campos
                textBox1.Clear();
                textBox2.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, introduce un número válido para la edad.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MenuEcep.Poli_
{
    public partial class Animal : Form
    {
        public Animal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                // 1. Obtener los datos de los TextBox
                string nombreAnimal = textBox1.Text;

                // Intentamos convertir la edad a número. Si no es un número, saltará al catch.
                int edad = int.Parse(textBox2.Text);

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(nombreAnimal))
                {
                    throw new Exception("El nombre del animal no puede estar vacío.");
                }

                // 2. Crear el elemento para el ListView
                ListViewItem fila = new ListViewItem(nombreAnimal); // Primera columna
                fila.SubItems.Add(nombreAnimal.ToString()+" + "+edad.ToString());                // Segunda columna
                // 1. Cambiamos la vista para que soporte columnas

                listView1.View = View.Details;
                // 2. Creamos las cabeceras de las columnas
                listView1.Columns.Add("Edad", 100);


                // 3. Agregar a la lista
                listView1.Items.Add(fila);

                // Limpiar campos después de agregar
                textBox1.Clear();
                textBox2.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, introduce un número válido para la edad.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Added missing event handler for label1.Click referenced in Designer
        private void label1_Click(object sender, EventArgs e)
        {
            // Simple behavior: focus the name textbox when label is clicked
            textBox1.Focus();
        }
    }
        
    
}

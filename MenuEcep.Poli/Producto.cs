using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MenuEcep.Poli_
{
    public partial class Producto : Form
    {
        public Producto()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        
            try
            {
                // 1. Obtener y validar datos de los TextBoxes
                string nombre = lbNombre.Text;
                decimal precio = decimal.Parse(lbPrecio.Text); // Aquí puede saltar la excepción

                if (string.IsNullOrWhiteSpace(nombre))
                    throw new Exception("El nombre no puede estar vacío.");

                // 2. Crear el elemento para el ListView
                ListViewItem fila = new ListViewItem(nombre);
                fila.SubItems.Add(precio.ToString("C2")); // "C2" da formato de moneda

                // 3. Agregar al control
                listView1.Items.Add(fila);

                // Limpiar campos
                lbNombre.Clear();
                lbPrecio.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingresa un precio numérico válido.", "Error de formato");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }


    }
    
}

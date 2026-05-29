using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MenuEcep.Poli_
{
    public partial class computadora : Form
    {
        public computadora()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Obtener datos de los TextBox (cambia los nombres si son distintos)
                string marca = lbMarca.Text;
                string componente = lbComponente.Text;

                // 2. Validación manual para disparar la excepción
                if (string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(componente))
                {
                    throw new Exception("Los campos de texto no pueden estar vacíos.");
                }

                // 3. Crear el renglón y agregarlo
              
                ListViewItem fila = new ListViewItem(marca); // Primera columna
                fila.SubItems.Add(componente);              // Segunda columna

                listView1.Items.Add(fila);

                // Limpiar para la siguiente entrada
                lbMarca.Clear();
                lbComponente.Clear();
            }
            catch (Exception ex)
            {
                // Esto atrapará cualquier error y te dirá qué pasó
                MessageBox.Show("Hubo un problema: " + ex.Message, "Error de Registro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    
    
}

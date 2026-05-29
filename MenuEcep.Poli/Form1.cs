namespace MenuEcep.Poli_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            Producto ventproducto = new Producto();
            ventproducto.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Sumar ventSumar = new Sumar();
            ventSumar.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Animal ventAnimal = new Animal();
            ventAnimal.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Persona ventPersona = new Persona();
            ventPersona.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            computadora ventComputadora = new computadora();
            ventComputadora.Show();
        }

        }
    }


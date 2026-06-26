namespace NeivaSAS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           ClaveInicio clave = new ClaveInicio();
            clave.ClaveValidar(Clave.Text);
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

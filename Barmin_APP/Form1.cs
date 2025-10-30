namespace Barmin_APP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form2 nuevoFormulario = new Form2();
            nuevoFormulario.ShowDialog();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form3 nuevoFormulario = new Form3();
            nuevoFormulario.ShowDialog();
            this.Close();
        }
    }
}

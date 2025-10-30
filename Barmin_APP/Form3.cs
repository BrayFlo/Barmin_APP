using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//Importamos la libreria sqlserver
using Microsoft.Data.SqlClient;

namespace Barmin_APP
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }


        private void Form3_Load(object sender, EventArgs e)
        {

        }

        //crear un metodo login
        private void login()
        {
            SqlConnection cn = new SqlConnection(@"Data Source=DESKTOP-S7412QK\SA;Initial Catalog=barmin;Persist Security Info=True;User ID=sa;Password=12345;TrustServerCertificate=True");
            cn.Open();
            SqlCommand cm = new SqlCommand("select usuario, pass from bartender where usuario='" + textBox1.Text + "'and pass='" + textBox2.Text + "'", cn);
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Login Exitoso", "Sistema");
                //Si las credenciales son correctas abre el formulario del bartender
                Form4 fr = new Form4();
                fr.ShowDialog();
            }
            else
                MessageBox.Show("Login Incorrecto", "Sistema");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //aqui llamamos el metodo login
            login();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form1 nuevoFormulario = new Form1();
            nuevoFormulario.ShowDialog();
            this.Close();
        }
    }
}

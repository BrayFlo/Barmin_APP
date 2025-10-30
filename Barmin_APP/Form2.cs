//Importamos la libreria sql server
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Barmin_APP
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        //crear metodo login
        private void login()
        {
            SqlConnection cn = new SqlConnection(@"Data Source=DESKTOP-S7412QK\SA;Initial Catalog=barmin;Integrated Security=True;TrustServerCertificate=True");
            cn.Open();
            SqlCommand cm = new SqlCommand("select usuario, pass from admin where usuario='" + textBox1.Text + "'and pass='" + textBox2.Text + "'", cn);
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Login Exitoso", "Sistema");
                //si las credenciales son correctas se bare el formulario del administrador
                Form5 fr = new Form5();
                fr.ShowDialog();
            }
            else
                MessageBox.Show("Login Incorrecto", "Sistema");


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //aqui llamamos al metodo login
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

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistemaa
{
    public partial class frmregistro : Form
    {
        public frmregistro()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            usuarios usuario = new usuarios();
            usuario.Usuario = txtusuario.Text;
            usuario.Password = txtpasword.Text;
            string confirmar = txtconpasword.Text;
            usuario.Nombre = txtnombre.Text;

            // Crear un objeto del controlador
            controlador control = new controlador();

            // Llamar al método de registro
            string respuesta = control.ctrlRegistro(usuario.Nombre, usuario.Usuario, usuario.Password, confirmar);

            // Mostrar la respuesta al usuario
            MessageBox.Show(respuesta);
        }
    }
}




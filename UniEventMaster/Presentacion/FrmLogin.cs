using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmLogin : Form
    {
        private NAcceso nAcceso = new NAcceso();
        public FrmLogin()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string txtUser = txtUsuario.Text.Trim();
            string txtPass = txtPassword.Text;

            if (nAcceso.ValidarCredenciales(txtUser, txtPass))
            {
                MessageBox.Show($"¡Acceso Concedido!\nRol: {NAcceso.RolActual}",
                                "UniEvent Máster", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FrmMenuPrincipal menu = new FrmMenuPrincipal();

                this.Hide();       
                menu.ShowDialog(); 
                this.Close();      
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Inténtelo de nuevo.",
                                "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPassword.Clear();
                txtUsuario.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrar.Checked)
            {
                txtPassword.PasswordChar = '\0'; 
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }
    }
}
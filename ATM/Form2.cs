using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ATM
{
    public partial class Form2 : Form
    {
        private string nombreUsuario;

        // Constructor con parámetro que recibe el usuario
        public Form2(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;

            // Asigna el nombre al Label de tu diseño
            lblBIENVENIDO.Text = "Bienvenido, " + nombreUsuario;
        }

        // Constructor por defecto (para el diseñador de Visual Studio)
        public Form2()
        {
            InitializeComponent();
        }

        private void btnREGRESAR_Click(object sender, EventArgs e)
        {
            Form1 FormAnterior = new Form1();
            FormAnterior.MdiParent = this.MdiParent;
            FormAnterior.Show();
            this.Close();
        }

        private void btnEFECTIVO_Click(object sender, EventArgs e)
        {
            FormRetiro ventanaRetiro = new FormRetiro();
            ventanaRetiro.MdiParent = this.MdiParent;
            ventanaRetiro.Show();
            this.Close();
        }

        private void btnDEPOSITO_Click(object sender, EventArgs e)
        {
            DEPOSITO ventanaDeposito = new DEPOSITO();
            ventanaDeposito.MdiParent = this.MdiParent;
            ventanaDeposito.Show();
            this.Close();
        }
    }
}
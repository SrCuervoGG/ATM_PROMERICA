using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ATM
{
    public partial class FormRetiro : Form
    {
        public FormRetiro()
        {
            InitializeComponent();
        }

        private void btnREGRESAR_Click(object sender, EventArgs e)
        {

            Form2 FormAnterior = new Form2();
            FormAnterior.MdiParent = this.MdiParent;
            FormAnterior.Show();
            this.Close();
        }

        private void btnLIMPIARR_Click(object sender, EventArgs e)
        {
            txtCANTIDAD.Clear();
        }

        private void btnSINCO_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 5m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnUNO_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 1m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnDIEZ_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 10m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnVEINTE_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 20m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnSINCUENTA_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 50m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnSIEN_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 100m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }
    }
}

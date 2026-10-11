using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ATM
{
    public partial class DEPOSITO : Form
    {
        public DEPOSITO()
        {
            InitializeComponent();
        }

        private void btnREGRESARRR_Click(object sender, EventArgs e)
        {
            Form2 FormAnterior = new Form2();
            FormAnterior.MdiParent = this.MdiParent;
            FormAnterior.Show();
            this.Close();
        }

        private void btnLIMPIARRR_Click(object sender, EventArgs e)
        {
            txtCANTIDAD.Clear();
        }

        private void btnSINCOO_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 5m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnUNOO_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 1m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnDIEESS_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 10m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnVEINTEE_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 20m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnSINCUENTAA_Click(object sender, EventArgs e)
        {

            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 50m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }

        private void btnSIENNN_Click(object sender, EventArgs e)
        {
            decimal ValorActual = 0;
            decimal.TryParse(txtCANTIDAD.Text, out ValorActual);
            decimal NuevoValor = ValorActual + 100m;
            txtCANTIDAD.Text = NuevoValor.ToString("0.00");
        }
    }
}

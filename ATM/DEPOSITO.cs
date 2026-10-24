using System;
using System.Windows.Forms;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public partial class DEPOSITO : Form
    {
        private string numeroTarjeta = "";

        public DEPOSITO(string tarjeta)
        {
            InitializeComponent();
            numeroTarjeta = tarjeta;
        }

        public DEPOSITO()
        {
            InitializeComponent();
        }

        private void btnREGRESARRR_Click(object sender, EventArgs e)
        {
            Form2 FormAnterior = new Form2(numeroTarjeta);
            FormAnterior.MdiParent = this.MdiParent;
            FormAnterior.Show();
            this.Close();
        }

        private void btnLIMPIARRR_Click(object sender, EventArgs e)
        {
            txtCANTIDAD.Clear();
        }

        private void SumarMonto(decimal valor)
        {
            decimal.TryParse(txtCANTIDAD.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal actual);
            txtCANTIDAD.Text = (actual + valor).ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void btnSINCOO_Click(object sender, EventArgs e) => SumarMonto(5m);
        private void btnUNOO_Click(object sender, EventArgs e) => SumarMonto(1m);
        private void btnDIEESS_Click(object sender, EventArgs e) => SumarMonto(10m);
        private void btnVEINTEE_Click(object sender, EventArgs e) => SumarMonto(20m);
        private void btnSINCUENTAA_Click(object sender, EventArgs e) => SumarMonto(50m);
        private void btnSIENNN_Click(object sender, EventArgs e) => SumarMonto(100m);

        private void btnDEPOSITAR_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCANTIDAD.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ConexionBD conexionBD = new ConexionBD();
                using (SqlConnection conexion = conexionBD.AbrirConexion())
                {
                    string query = "UPDATE CuentasBancarias SET Saldo = Saldo + @Monto WHERE NumeroTarjeta = @Tarjeta";
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Monto", monto);
                        cmd.Parameters.AddWithValue("@Tarjeta", numeroTarjeta.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Depósito realizado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form2 formAnterior = new Form2(numeroTarjeta);
                formAnterior.MdiParent = this.MdiParent;
                formAnterior.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
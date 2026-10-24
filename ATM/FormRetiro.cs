using System;
using System.Windows.Forms;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public partial class FormRetiro : Form
    {
        private string numeroTarjeta = "";

        public FormRetiro(string tarjeta)
        {
            InitializeComponent();
            numeroTarjeta = tarjeta;
        }

        public FormRetiro()
        {
            InitializeComponent();
        }

        private void btnREGRESAR_Click(object sender, EventArgs e)
        {
            Form2 FormAnterior = new Form2(numeroTarjeta);
            FormAnterior.MdiParent = this.MdiParent;
            FormAnterior.Show();
            this.Close();
        }

        private void btnLIMPIARR_Click(object sender, EventArgs e) => txtCANTIDAD.Clear();

        private void SumarMonto(decimal valor)
        {
            decimal.TryParse(txtCANTIDAD.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal actual);
            txtCANTIDAD.Text = (actual + valor).ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void btnUNO_Click(object sender, EventArgs e) => SumarMonto(1m);
        private void btnSINCO_Click(object sender, EventArgs e) => SumarMonto(5m);
        private void btnDIEZ_Click(object sender, EventArgs e) => SumarMonto(10m);
        private void btnVEINTE_Click(object sender, EventArgs e) => SumarMonto(20m);
        private void btnSINCUENTA_Click(object sender, EventArgs e) => SumarMonto(50m);
        private void btnSIEN_Click(object sender, EventArgs e) => SumarMonto(100m);

        private void btnCONFIRMAR_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCANTIDAD.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal montoRetiro) || montoRetiro <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ConexionBD conexionBD = new ConexionBD();
                using (SqlConnection conexion = conexionBD.AbrirConexion())
                {
                    string querySaldo = "SELECT Saldo FROM CuentasBancarias WHERE NumeroTarjeta = @Tarjeta";
                    decimal saldoActual = 0;

                    using (SqlCommand cmdSaldo = new SqlCommand(querySaldo, conexion))
                    {
                        cmdSaldo.Parameters.AddWithValue("@Tarjeta", numeroTarjeta.Trim());
                        object resultado = cmdSaldo.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            saldoActual = Convert.ToDecimal(resultado);
                        }
                    }

                    if (saldoActual < montoRetiro)
                    {
                        MessageBox.Show("Fondos insuficientes para realizar este retiro.", "Saldo Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string queryUpdate = "UPDATE CuentasBancarias SET Saldo = Saldo - @Monto WHERE NumeroTarjeta = @Tarjeta";
                    using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conexion))
                    {
                        cmdUpdate.Parameters.AddWithValue("@Monto", montoRetiro);
                        cmdUpdate.Parameters.AddWithValue("@Tarjeta", numeroTarjeta.Trim());
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Retiro realizado con éxito!", "Transacción Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
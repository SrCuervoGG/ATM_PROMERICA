using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace ATM
{
    public partial class Form2 : Form
    {
        private string nombreUsuario = "";

        public Form2(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;
            lblBIENVENIDO.Text = "Bienvenido";
            CargarSaldoActual();
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void CargarSaldoActual()
        {
            ConexionBD conexionBD = new ConexionBD();

            try
            {
                using (SqlConnection conexion = conexionBD.AbrirConexion())
                {
                    string query = "SELECT Saldo FROM CuentasBancarias WHERE NumeroTarjeta = @Tarjeta";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Tarjeta", nombreUsuario);
                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null && resultado != DBNull.Value)
                        {
                            decimal saldo = Convert.ToDecimal(resultado);
                            lblSaldo.Text = "$" + saldo.ToString("N2");
                            lblSaldo.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el saldo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ModificarSaldo(decimal montoCambio, string tipoTransaccion)
        {
            ConexionBD conexionBD = new ConexionBD();

            try
            {
                using (SqlConnection conexion = conexionBD.AbrirConexion())
                {
                    string query = "UPDATE CuentasBancarias SET Saldo = Saldo + @Monto WHERE NumeroTarjeta = @Tarjeta";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Monto", montoCambio);
                        cmd.Parameters.AddWithValue("@Tarjeta", nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarSaldoActual();
                MessageBox.Show($"{tipoTransaccion} realizado con éxito.", "Transacción Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar la transacción: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            FormRetiro ventanaRetiro = new FormRetiro(nombreUsuario);
            ventanaRetiro.MdiParent = this.MdiParent;
            ventanaRetiro.Show();
            this.Close();
        }

        private void btnDEPOSITO_Click(object sender, EventArgs e)
        {
            DEPOSITO ventanaDeposito = new DEPOSITO(nombreUsuario);
            ventanaDeposito.MdiParent = this.MdiParent;
            ventanaDeposito.Show();
            this.Close();
        }
    }
}